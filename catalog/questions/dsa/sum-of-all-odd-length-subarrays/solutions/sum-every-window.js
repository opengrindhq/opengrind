function sumOddLengthSubarrays(arr) {
  const n = arr.length;
  let total = 0;
  for (let start = 0; start < n; start++) {
    for (let end = start; end < n; end++) {
      const length = end - start + 1;
      if (length % 2 === 1) {
        let window = 0;
        for (let i = start; i <= end; i++) {
          window += arr[i];
        }
        total += window;
      }
    }
  }
  return total;
}
