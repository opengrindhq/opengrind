function kConcatenationMaxSum(arr, k) {
  const MOD = 1000000007;
  const n = arr.length;
  let best = 0, current = 0;
  for (let copy = 0; copy < k; copy++) {
    for (let place = 0; place < n; place++) {
      const grown = current + arr[place];
      current = Math.max(0, grown); // below zero: restart at the empty block
      best = Math.max(best, current);
    }
  }
  return best % MOD;
}
