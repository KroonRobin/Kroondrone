// video-resume.js
document.addEventListener('DOMContentLoaded', () => {
  const video = document.getElementById('bg-video');
  if (!video) return;

  const paused = video.hasAttribute('data-paused');
  const savedTime = parseFloat(localStorage.getItem('videoTime')) || 0;

  // Seek once the video knows its length, otherwise the seek can be ignored
  const seek = () => {
      video.currentTime = savedTime < video.duration - 1 ? savedTime : 0;
    if (paused) video.pause();
  };
  if (video.readyState >= 1) seek();
  else video.addEventListener('loadedmetadata', seek, { once: true });

  // If the video can't continue from the saved time, start again from the beginning
  video.addEventListener('error', () => {
      localStorage.removeItem('videoTime');
      video.load();
  }, { once: true });

  // Only pages where the video plays update the saved time
  if (!paused) {
    const save = () => localStorage.setItem('videoTime', video.currentTime);
    video.addEventListener('timeupdate', save);
    window.addEventListener('pagehide', save); // exact frame at the moment you leave
  }
});