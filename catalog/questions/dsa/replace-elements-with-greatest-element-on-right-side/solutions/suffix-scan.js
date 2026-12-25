function replaceElements(arr) {
  const n = arr.length;
  const result = [];
  for (let i = 0; i < n; i++) {
    let best = -1;
    for (let j = i + 1; j < n; j++) {
      if (arr[j] > best) {
        best = arr[j];
      }
    }
    result.push(best);
  }
  return result;
}
