function maximumSubsequenceCount(text, pattern) {
  const first = pattern[0], second = pattern[1];
  let best = 0;
  // Slot k sits just before position k. The last slot sits after the whole text.
  for (let slot = 0; slot <= text.length; slot++) {
    const withFirst = text.slice(0, slot) + first + text.slice(slot);
    const withSecond = text.slice(0, slot) + second + text.slice(slot);
    const copiesFirst = countCopies(withFirst, first, second);
    const copiesSecond = countCopies(withSecond, first, second);
    best = Math.max(best, copiesFirst, copiesSecond);
  }
  return best;
}

function countCopies(s, first, second) {
  let copies = 0, seenFirst = 0;
  for (const ch of s) {
    // Check the second letter before counting the first, so one position never pairs with itself.
    if (ch === second) copies += seenFirst;
    if (ch === first) seenFirst++;
  }
  return copies;
}
