function minSumOfLengths(arr, target) {
  const windows = [];
  const n = arr.length;
  for (let start = 0; start < n; start++) {
    let total = 0;
    for (let end = start; end < n; end++) {
      total += arr[end];
      if (total === target) windows.push([start, end]);
      if (total >= target) break;
    }
  }
  let best = -1;
  for (let i = 0; i < windows.length; i++) {
    for (let j = i + 1; j < windows.length; j++) {
      const first = windows[i];
      const second = windows[j];
      if (first[1] < second[0] || second[1] < first[0]) {
        const length = (first[1] - first[0] + 1) + (second[1] - second[0] + 1);
        if (best === -1 || length < best) best = length;
      }
    }
  }
  return best;
}
