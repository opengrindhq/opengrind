function containsPattern(arr, m, k) {
  const needed = m * (k - 1);
  let run = 0;
  for (let i = 0; i + m < arr.length; i++) {
    if (arr[i] === arr[i + m]) {
      run++;
      if (run >= needed) {
        return true;
      }
    } else {
      run = 0;
    }
  }
  return false;
}
