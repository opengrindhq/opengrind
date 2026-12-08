function shiftDistance(s, t, nextCost, previousCost) {
  const best = Array.from({ length: 26 }, () => new Array(26).fill(0));
  for (let a = 0; a < 26; a++) {
    const forward = new Array(26).fill(0);
    const backward = new Array(26).fill(0);
    for (let step = 1; step < 26; step++) {
      forward[step] = forward[step - 1] + nextCost[(a + step - 1) % 26];
      backward[step] = backward[step - 1] + previousCost[(a - step + 1 + 26) % 26];
    }
    for (let b = 0; b < 26; b++) {
      const d = (b - a + 26) % 26;
      best[a][b] = Math.min(forward[d], backward[(26 - d) % 26]);
    }
  }
  let total = 0;
  for (let i = 0; i < s.length; i++) {
    total += best[s.charCodeAt(i) - 97][t.charCodeAt(i) - 97];
  }
  return total;
}
