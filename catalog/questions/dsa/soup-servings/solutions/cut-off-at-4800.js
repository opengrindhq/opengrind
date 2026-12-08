function soupServings(n) {
  // Past 4,800 ml the answer is within 10^-5 of 1, so there is no need to work it out.
  if (n >= 4800) return 1.0;
  const units = Math.ceil(n / 25); // the volume in units of 25 ml, rounded up
  const memo = Array.from({ length: units + 1 }, () => new Array(units + 1).fill(-1));
  const prob = (a, b) => {
    if (a <= 0 && b <= 0) return 0.5; // both empty at the same time: half a win for A
    if (a <= 0) return 1.0;
    if (b <= 0) return 0.0;
    if (memo[a][b] >= 0) return memo[a][b];
    const value = 0.25 * (prob(a - 4, b) + prob(a - 3, b - 1) + prob(a - 2, b - 2) + prob(a - 1, b - 3));
    memo[a][b] = value;
    return value;
  };
  return prob(units, units);
}
