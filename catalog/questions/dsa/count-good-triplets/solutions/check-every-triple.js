function countGoodTriplets(arr, a, b, c) {
  const n = arr.length;
  let count = 0;
  for (let i = 0; i < n; i++) {
    for (let j = i + 1; j < n; j++) {
      const gapIj = Math.abs(arr[i] - arr[j]);
      if (gapIj > a) continue; // every triple starting with this pair fails
      for (let k = j + 1; k < n; k++) {
        const gapJk = Math.abs(arr[j] - arr[k]);
        const gapIk = Math.abs(arr[i] - arr[k]);
        const good = gapJk <= b && gapIk <= c;
        if (good) count++;
      }
    }
  }
  return count;
}
