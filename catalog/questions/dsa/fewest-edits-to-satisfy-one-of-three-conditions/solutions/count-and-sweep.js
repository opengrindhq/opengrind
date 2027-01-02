function minCharacters(a, b) {
  const countA = new Array(26).fill(0);
  const countB = new Array(26).fill(0);
  for (const ch of a) countA[ch.charCodeAt(0) - 97]++;
  for (const ch of b) countB[ch.charCodeAt(0) - 97]++;
  const lenA = a.length, lenB = b.length;
  let best = lenA + lenB;
  for (let x = 0; x < 26; x++) {
    best = Math.min(best, (lenA - countA[x]) + (lenB - countB[x]));
  }
  let atOrBelowA = 0, atOrBelowB = 0;
  for (let c = 0; c < 25; c++) {
    atOrBelowA += countA[c];
    atOrBelowB += countB[c];
    const aboveA = lenA - atOrBelowA, aboveB = lenB - atOrBelowB;
    const bFirst = aboveB + atOrBelowA;
    const aFirst = aboveA + atOrBelowB;
    best = Math.min(best, aFirst, bFirst);
    // Every character is at or before the line, so later lines cost the same.
    if (aboveA === 0 && aboveB === 0) break;
  }
  return best;
}
