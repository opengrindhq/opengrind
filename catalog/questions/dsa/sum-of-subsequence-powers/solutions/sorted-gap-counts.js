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
    // Just before a[j] in a group comes a value of at most highest[j]. Those are a prefix of a, up to lim[j].
    const highest = a.map((value) => value - t);
    const lim = highest.map((value) => upperBound(a, value) - 1);
    let ways = new Array(n).fill(1);
    for (let size = 2; size <= k; size++) {
      const shorter = ways;
      const pref = new Array(n + 1).fill(0);
      for (let i = 0; i < n; i++) pref[i + 1] = (pref[i] + shorter[i]) % MOD;
      ways = lim.map((l) => (l >= 0 ? pref[l + 1] : 0));
    }
    const count = ways.reduce((s, w) => (s + w) % MOD, 0);
    const rise = t - prevGap;
    const added = BigInt(rise) * BigInt(count);
    total = (total + added) % MODn;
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
