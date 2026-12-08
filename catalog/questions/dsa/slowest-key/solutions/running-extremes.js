function slowestKey(releaseTimes, keysPressed) {
  let bestKey = keysPressed[0];
  let maxDuration = releaseTimes[0];
  for (let i = 1; i < releaseTimes.length; i++) {
    const dur = releaseTimes[i] - releaseTimes[i - 1];
    const ch = keysPressed[i];
    if (dur > maxDuration || (dur === maxDuration && ch > bestKey)) {
      maxDuration = dur;
      bestKey = ch;
    }
  }
  return bestKey;
}
