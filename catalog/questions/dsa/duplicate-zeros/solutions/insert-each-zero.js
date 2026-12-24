function duplicateZeros(arr) {
  const n = arr.length;
  let i = 0;
  while (i < arr.length) {
    const value = arr[i];
    if (value === 0) {
      arr.splice(i + 1, 0, 0);
      i += 2;
    } else {
      i += 1;
    }
  }
  arr.length = n;
}
