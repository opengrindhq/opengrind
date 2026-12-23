function countSubsets(arr, k) {
  const MOD = 1000000007;
  const choices = 2 ** arr.length;
  let count = 0;
  for (let mask = 0; mask < choices; mask++) {
    // Each bit of mask says whether that position is in the subset.
    const chosen = [];
    for (let i = 0; i < arr.length; i++) {
      if (Math.floor(mask / 2 ** i) % 2 === 1) chosen.push(i);
    }
    let s = 0;
    for (const i of chosen) s += arr[i];
    if (s === k) count++;
  }
  return count % MOD;
}
