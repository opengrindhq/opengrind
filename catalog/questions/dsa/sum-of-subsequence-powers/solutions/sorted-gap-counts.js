function sumOfPowers(nums, k) {
  const MOD = 1000000007;
  const a = [...nums].sort((x, y) => x - y);
  const n = a.length;
  const gapSet = new Set();
  for (let i = 0; i < n; i++)
    for (let j = i + 1; j < n; j++)
      if (a[j] > a[i]) gapSet.add(a[j] - a[i]);
  const gaps = [...gapSet].sort((x, y) => x - y);
  const MODn = BigInt(MOD);
  let total = 0n;
  let prevGap = 0;
  for (const t of gaps) {
    const lim = a.map((v) => upperBound(a, v - t) - 1);
    let ways = new Array(n).fill(1);
    for (let step = 0; step < k - 1; step++) {
      const pref = new Array(n + 1).fill(0);
      for (let i = 0; i < n; i++) pref[i + 1] = (pref[i] + ways[i]) % MOD;
      ways = lim.map((l) => (l >= 0 ? pref[l + 1] : 0));
    }
    const count = ways.reduce((s, w) => (s + w) % MOD, 0);
    total = (total + BigInt(t - prevGap) * BigInt(count)) % MODn;
    prevGap = t;
  }
  return Number(total);
}

function upperBound(arr, value) {
  let lo = 0;
  let hi = arr.length;
  while (lo < hi) {
    const mid = (lo + hi) >> 1;
    if (arr[mid] <= value) lo = mid + 1;
    else hi = mid;
  }
  return lo;
}
