function duplicateZeros(arr) {
  const n = arr.length;
  let zeros = 0;
  for (const x of arr) {
    if (x === 0) zeros++;
  }
  let src = n - 1;
  let dst = n - 1 + zeros;
  while (src >= 0) {
    if (dst < n) arr[dst] = arr[src];
    dst--;
    if (arr[src] === 0) {
      if (dst < n) arr[dst] = 0;
      dst--;
    }
    src--;
  }
}
