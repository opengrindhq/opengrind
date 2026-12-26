function slowestKey(releaseTimes, keysPressed) {
  const pairs = [[releaseTimes[0], keysPressed[0]]];
  for (let i = 1; i < releaseTimes.length; i++) {
    pairs.push([releaseTimes[i] - releaseTimes[i - 1], keysPressed[i]]);
  }
  pairs.sort((a, b) => {
    if (a[0] !== b[0]) return b[0] - a[0];
    return a[1] > b[1] ? -1 : a[1] < b[1] ? 1 : 0;
  });
  return pairs[0][1];
}
