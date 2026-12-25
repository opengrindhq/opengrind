function maximumScore(nums, k) {
  const MOD = 1000000007n;
  const n = nums.length;
  let top = 1;
  for (const v of nums) top = Math.max(top, v);
  const omega = new Array(top + 1).fill(0);
  for (let p = 2; p <= top; p++) {
    if (omega[p] === 0) {
      for (let m = p; m <= top; m += p) omega[m]++;
    }
  }

  const score = nums.map((v) => omega[v]);
  const times = new Array(n).fill(0);
  for (let i = 0; i < n; i++) {
    let lo = i;
    while (lo > 0 && score[lo - 1] < score[i]) lo--;
    let hi = i;
    while (hi < n - 1 && score[hi + 1] <= score[i]) hi++;
    const starts = i - lo + 1;
    const ends = hi - i + 1;
    const blocks = starts * ends; // any start goes with any end
    times[i] = blocks;
  }

  const powmod = (base, exp) => {
    let r = 1n;
    let b = BigInt(base) % MOD;
    let e = BigInt(exp);
    while (e > 0n) {
      if (e & 1n) r = (r * b) % MOD;
      b = (b * b) % MOD;
      e >>= 1n;
    }
    return r;
  };

  const order = [...Array(n).keys()].sort((a, b) => nums[b] - nums[a]);
  let result = 1n;
  let remaining = k;
  for (const i of order) {
    if (remaining === 0) break;
    const take = Math.min(remaining, times[i]);
    result = (result * powmod(nums[i], take)) % MOD;
    remaining -= take;
  }
  return Number(result);
}
