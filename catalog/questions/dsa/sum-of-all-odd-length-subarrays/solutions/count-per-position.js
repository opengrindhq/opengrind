function sumOddLengthSubarrays(arr) {
  const n = arr.length;
  let total = 0;
  for (let i = 0; i < n; i++) {
    const left = i + 1;
    const right = n - i;
    total += arr[i] * Math.floor((left * right + 1) / 2);
  }
  return total;
}
