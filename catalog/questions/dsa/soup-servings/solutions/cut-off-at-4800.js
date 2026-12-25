function soupServings(n) {
  // From 4,800 ml up the answer is within 10^-5 of 1, so there is no need to work it out.
  if (n >= 4800) return 1.0;
  const units = Math.ceil(n / 25); // the volume in units of 25 ml, rounded up
  const servings = [[4, 0], [3, 1], [2, 2], [1, 3]]; // units of A and of B
  const memo = Array.from({ length: units + 1 }, () => new Array(units + 1).fill(-1));
  const prob = (a, b) => {
    if (a === 0 && b === 0) return 0.5; // both empty at the same time: half a win for A
    if (a === 0) return 1.0;
    if (b === 0) return 0.0;
    if (memo[a][b] >= 0) return memo[a][b];
    let total = 0;
    for (const [serveA, serveB] of servings) {
      const leftA = Math.max(a - serveA, 0); // a serving takes what is left, never more
      const leftB = Math.max(b - serveB, 0);
      const chance = prob(leftA, leftB);
      total += chance;
    }
    const value = 0.25 * total; // each serving is picked with chance one quarter
    memo[a][b] = value;
    return value;
  };
  const answer = prob(units, units);
  return answer;
}
