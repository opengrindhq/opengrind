function kConcatenationMaxSum(arr, k) {
  const MOD = 1000000007;
  const values = [];
  for (let c = 0; c < k; c++) {
    for (const x of arr) values.push(x);
  }
  let best = 0; // the empty block
  for (let start = 0; start < values.length; start++) {
    let total = 0;
    let fromHere = 0; // largest sum of a block from this start, the empty block included
    for (let end = start; end < values.length; end++) {
      total += values[end];
      fromHere = Math.max(fromHere, total);
    }
    best = Math.max(best, fromHere);
  }
  return best % MOD;
}
