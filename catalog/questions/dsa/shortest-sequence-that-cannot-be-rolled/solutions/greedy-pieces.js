function shortestMissingSequence(rolls, k) {
  let seen = new Set();
  let pieces = 0;
  for (const r of rolls) {
    seen.add(r);
    if (seen.size === k) {
      pieces++;
      seen = new Set();
    }
  }
  return pieces + 1;
}
