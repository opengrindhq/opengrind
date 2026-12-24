function duplicateZeros(arr) {
  const n = arr.length;
  let zeros = 0;
  for (const x of arr) {
    if (x === 0) zeros++;
  }
  // The final layout has n + zeros slots. Fill it from the back, reading the original values.
  let src = n - 1;
  let dst = n - 1 + zeros;
  while (src >= 0) {
    const value = arr[src];
    if (dst < n) arr[dst] = value;
    dst--;
    if (value === 0) {
      if (dst < n) arr[dst] = 0;
      dst--;
    }
    src--;
  }
}
