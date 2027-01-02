function containsPattern(arr, m, k) {
  const length = m * k;
  for (let start = 0; start + length <= arr.length; start++) {
    let repeats = true;
    for (let j = 0; j < length; j++) {
      const place = start + j;
      const want = arr[start + (j % m)]; // the same spot in the first copy of the block
      if (arr[place] !== want) {
        repeats = false;
        break;
      }
    }
    if (repeats) {
      return true;
    }
  }
  return false;
}
