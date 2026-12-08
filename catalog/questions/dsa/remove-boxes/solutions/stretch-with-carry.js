function removeBoxes(boxes) {
  const n = boxes.length;
  const memo = new Map();

  function solve(left, right, carried) {
    if (left > right) return 0;
    while (left < right && boxes[left + 1] === boxes[left]) {
      left++;
      carried++;
    }
    const key = `${left},${right},${carried}`;
    if (memo.has(key)) return memo.get(key);
    let best = (carried + 1) * (carried + 1) + solve(left + 1, right, 0);
    for (let mid = left + 1; mid <= right; mid++) {
      if (boxes[mid] === boxes[left]) {
        best = Math.max(best, solve(left + 1, mid - 1, 0) + solve(mid, right, carried + 1));
      }
    }
    memo.set(key, best);
    return best;
  }

  return solve(0, n - 1, 0);
}
