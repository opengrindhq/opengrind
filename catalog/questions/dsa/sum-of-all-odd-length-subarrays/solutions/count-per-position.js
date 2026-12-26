function sumOddLengthSubarrays(arr) {
  const n = arr.length;
  let total = 0;
  for (let i = 0; i < n; i++) {
    const value = arr[i];
    const starts = i + 1;
    const ends = n - i;
    const pairs = starts * ends;
    const count = Math.floor((pairs + 1) / 2);
    const share = value * count;
    total += share;
  }
  return total;
}
