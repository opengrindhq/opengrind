function containsPattern(arr, m, k) {
  const needed = m * (k - 1);
  let run = 0;
  for (let i = 0; i + m < arr.length; i++) {
    const ahead = i + m;
    if (arr[i] === arr[ahead]) {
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
