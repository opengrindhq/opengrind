function maximumSubsequenceCount(text, pattern) {
  const first = pattern[0], second = pattern[1];
  let pairs = 0, seenFirst = 0, seenSecond = 0;
  for (const ch of text) {
    if (ch === second) {
      pairs += seenFirst;
      seenSecond++;
    }
    if (ch === first) seenFirst++;
  }
  return pairs + Math.max(seenFirst, seenSecond);
}
