const MOD = 1000000007;

function numberOfWays(n, x, y) {
  let total = 0;
  // placement[p] is the stage of performer p.
  const placement = new Array(n).fill(1);
  while (true) {
    const bands = new Set(placement).size;
    let events = 1;
    for (let band = 0; band < bands; band++) events = (events * y) % MOD;
    total = (total + events) % MOD;

    // Next placement: count up like the digits of a number.
    let p = n - 1;
    while (p >= 0 && placement[p] === x) placement[p--] = 1;
    if (p < 0) return total;
    placement[p]++;
  }
}
