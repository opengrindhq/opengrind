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
  // A first letter at the start pairs with every second letter; a second letter at the end pairs with every first.
  const fromStart = pairs + seenSecond;
  const fromEnd = pairs + seenFirst;
  const best = Math.max(fromStart, fromEnd);
  return best;
}
