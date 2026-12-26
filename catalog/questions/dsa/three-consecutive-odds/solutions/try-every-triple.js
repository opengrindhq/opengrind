function threeConsecutiveOdds(arr) {
  const n = arr.length;
  for (let i = 0; i < n; i++) {
    for (let j = i + 1; j < n; j++) {
      for (let k = j + 1; k < n; k++) {
        const neighbours = j === i + 1 && k === j + 1;
        const odds = (arr[i] % 2) + (arr[j] % 2) + (arr[k] % 2);
        const found = neighbours && odds === 3;
        if (found) return true;
      }
    }
  }
  return false;
}
