using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QuartzTypeLib;
using System.Windows.Forms;
using System.IO;
using Timer = System.Windows.Forms.Timer;

namespace Lecteur_Media
{
    public class LecteurMedia
    {
        public Timer mediaTimer = new Timer();
        public List<String> playlist;

        public QuartzTypeLib.IMediaControl MusicCtrl = null;
        public QuartzTypeLib.IBasicAudio AudioCtrl = null;
        public QuartzTypeLib.IMediaPosition PositionCtrl = null;
        public QuartzTypeLib.FilgraphManager GManager = null;
        public int MusicVolume = 50, currentMusic = -1;
        public bool playing = false;

        public event EventHandler CurrentMusicEnd, CurrentMusicStoped, CurrentMusicPlayed, CurrentMusicPaused, NextMusicPlayed, PreviousMusicPlayed, MusicLoaded;

        public LecteurMedia(List<String> pPlaylist)
        {
            playlist = pPlaylist;
            mediaTimer.Interval = 500;
            mediaTimer.Tick += mediaTimer_Tick;
            if (playlist.Count > 0)
            {
                currentMusic = 0;
                loadMusic(playlist[0]);
            }
        }

        public void update()
        {
            //if (playlist.Count > 0 && currentMusic == -1)
            if (playlist.Count > 0)
            {
                currentMusic = 0;
                loadMusic(playlist[0]);
                playMusic();
            }
            else if (playlist.Count == 0)
            {
                currentMusic = -1;
            }
        }

        public String getTitle()
        {
            return Path.GetFileNameWithoutExtension(playlist[currentMusic]);
        }

        public void addToPlaylist(String musicPath)
        {
            playlist.Add(musicPath);
            update();
        }

        public void removeFromPlaylist(String musicPath)
        {
            playlist.Remove(musicPath);
            update();
        }

        private void mediaTimer_Tick(object sender, EventArgs e)
        {
            if (PositionCtrl.CurrentPosition >= PositionCtrl.Duration)
            {
                stopMusic();
                //nextMusic();
                playMusic();
                OnCurrentMusicEnd(EventArgs.Empty);
            }
        }

        public void playRandom(bool randomPlay)
        {
            stopMusic();
            if (randomPlay)
            {
                Random rnd = new Random(DateTime.Now.Second + DateTime.Now.Minute);

                for (int i = 0; i < 1000; i++)
                {
                    int x = rnd.Next(0, playlist.Count);
                    int y = rnd.Next(0, playlist.Count);

                    String temp = playlist[x];
                    playlist[x] = playlist[y];
                    playlist[y] = temp;
                }
            }
            else
            {
                playlist.Sort();
            }

            if (playlist.Count > 0)
            {
                loadMusic(playlist[0]);
                playMusic();
            }
        }

        public void loadMusic(String url)
        {
            if (url != null)
            {
                GManager = new QuartzTypeLib.FilgraphManager();
                MusicCtrl = (QuartzTypeLib.IMediaControl)GManager;
                try
                {
                    MusicCtrl.RenderFile(url);
                }
                catch (Exception e)
                {
                    MessageBox.Show(e.Message + "\n" + url);
                    Environment.Exit(0);
                }
                AudioCtrl = (QuartzTypeLib.IBasicAudio)MusicCtrl;
                PositionCtrl = (QuartzTypeLib.IMediaPosition)MusicCtrl;

                /* Adapatation des echelles 
                ( MusicVolume : entre 0 et 100; Audio.Volume : entre -10000 et 0 )*/
                AudioCtrl.Volume = Convert.ToInt32(-0.0004 * Math.Pow(MusicVolume, 4)
                                                    + 0.1107 * Math.Pow(MusicVolume, 3)
                                                    - 11.334 * MusicVolume * MusicVolume
                                                    + 525.95 * MusicVolume
                                                    - 10000);
            }
            OnMusicLoaded(EventArgs.Empty);
        }

        public void setVolume(int volume)
        {
            MusicVolume = 91 * volume / 100;
            /* Adapatation des echelles 
            ( MusicVolume : entre 0 et 100; Audio.Volume : entre -10000 et 0 )*/
            AudioCtrl.Volume = Convert.ToInt32(-0.0004 * Math.Pow(MusicVolume, 4)
                                                    + 0.1107 * Math.Pow(MusicVolume, 3)
                                                    - 11.334 * MusicVolume * MusicVolume
                                                    + 525.95 * MusicVolume
                                                    - 10000);
        }

        public void stopMusic()
        {
            if (MusicCtrl != null)
            {
                MusicCtrl.Stop();
                PositionCtrl.CurrentPosition = 0;
                playing = false;
            }
            mediaTimer.Stop();
            OnCurrentMusicStoped(EventArgs.Empty);
        }

        public void playMusic()
        {
            MusicCtrl.Run();
            mediaTimer.Start();
            playing = true;
            OnCurrentMusicPlayed(EventArgs.Empty);
        }

        public void jumpForward(int jump)
        {
            PositionCtrl.CurrentPosition += jump;
            if (PositionCtrl.CurrentPosition > PositionCtrl.Duration)
                PositionCtrl.CurrentPosition = PositionCtrl.Duration;
        }
        
        public void jumpBackward(int jump)
        {
            PositionCtrl.CurrentPosition -= jump;
            if (PositionCtrl.CurrentPosition < 0)
                PositionCtrl.CurrentPosition = 0;
        }

        public void jumpTo(int jump)
        {
            if (jump < 0)
                PositionCtrl.CurrentPosition = 0;
            else if (jump > PositionCtrl.Duration)
                PositionCtrl.CurrentPosition = PositionCtrl.Duration;
            else
                PositionCtrl.CurrentPosition = jump;
        }

        public void pauseMusic()
        {
            if (MusicCtrl != null)
            {
                if (playing) // Pause s'il y a une lecture courante
                {
                    MusicCtrl.Pause();
                    playing = false;
                }
            }
            mediaTimer.Stop();
            OnCurrentMusicPaused(EventArgs.Empty);
        }
        public void nextMusic()
        {
            stopMusic();
            currentMusic = (currentMusic + 1) % playlist.Count;
            if (playlist.Count > 0)
            {
                loadMusic(playlist[currentMusic]);
                playMusic();
            }
            OnNextMusicPlayed(EventArgs.Empty);
        }
        public void previousMusic()
        {
            stopMusic();
            currentMusic = (currentMusic - 1 + playlist.Count) % playlist.Count;
            if (playlist.Count > 0)
            {
                loadMusic(playlist[currentMusic]);
                playMusic();
            }
            OnPreviousMusicPlayed(EventArgs.Empty);
        }

        public void OnCurrentMusicEnd(EventArgs arg)
        {
            if (CurrentMusicEnd != null)
                CurrentMusicEnd(this, arg);
        }

        public void OnCurrentMusicStoped(EventArgs arg)
        {
            if (CurrentMusicStoped != null)
                CurrentMusicStoped(this, arg);
        }

        public void OnCurrentMusicPlayed(EventArgs arg)
        {
            if (CurrentMusicPlayed != null)
                CurrentMusicPlayed(this, arg);
        }

        public void OnCurrentMusicPaused(EventArgs arg)
        {
            if (CurrentMusicPaused != null)
                CurrentMusicPaused(this, arg);
        }

        public void OnNextMusicPlayed(EventArgs arg)
        {
            if (NextMusicPlayed != null)
                NextMusicPlayed(this, arg);
        }

        public void OnPreviousMusicPlayed(EventArgs arg)
        {
            if (PreviousMusicPlayed != null)
                PreviousMusicPlayed(this, arg);
        }

        public void OnMusicLoaded(EventArgs arg)
        {
            if (MusicLoaded != null)
                MusicLoaded(this, arg);
        }
    }
}
