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
    // The front block goes now.
    const block = carried + 1;
    const score = block * block;
    const rest = solve(left + 1, right, 0);
    const alone = score + rest;
    let best = alone;
    // Or it waits for a later box of its colour, and everything between is cleared first.
    for (let mid = left + 1; mid <= right; mid++) {
      if (boxes[mid] === boxes[left]) {
        const between = solve(left + 1, mid - 1, 0);
        const joined = solve(mid, right, block);
        const together = between + joined;
        best = Math.max(best, together);
      }
    }
    memo.set(key, best);
    return best;
  }

  return solve(0, n - 1, 0);
}
