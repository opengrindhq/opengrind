function minCharacters(a, b) {
  let best = a.length + b.length;
  // Third rule: both strings become the same single letter.
  for (let x = 0; x < 26; x++) {
    const letter = String.fromCharCode(97 + x);
    let changes = 0;
    for (const ch of a) if (ch !== letter) changes++;
    for (const ch of b) if (ch !== letter) changes++;
    best = Math.min(best, changes);
  }
  // First two rules: draw a line after one letter, then read both strings against it.
  for (let c = 0; c < 25; c++) {
    const letter = String.fromCharCode(97 + c);
    const aboveA = [], belowB = [];
    for (let i = 0; i < a.length; i++) if (a[i] > letter) aboveA.push(i);
    for (let i = 0; i < b.length; i++) if (b[i] <= letter) belowB.push(i);
    // Each character is on the wrong side for exactly one of the two orders.
    const bFirst = (a.length - aboveA.length) + (b.length - belowB.length);
    const aFirst = aboveA.length + belowB.length;
    best = Math.min(best, aFirst, bFirst);
    // Every character is at or before the line, so later lines cost the same.
    if (aboveA.length === 0 && belowB.length === b.length) break;
  }
  return best;
}
