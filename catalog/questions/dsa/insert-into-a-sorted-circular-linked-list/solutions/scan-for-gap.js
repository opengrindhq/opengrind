function insertIntoCircle(circle, insertVal) {
  const n = circle.length;
  if (n === 0) return [insertVal];
  for (let k = 0; k < n; k++) {
    const cur = circle[k], nxt = circle[(k + 1) % n];
    const fits = cur <= insertVal && insertVal <= nxt;
    const atDrop = cur > nxt && (insertVal >= cur || insertVal <= nxt);
    if (fits || atDrop) {
      return [...circle.slice(0, k + 1), insertVal, ...circle.slice(k + 1)];
    }
  }
  // No drop at all means every value is equal, so any spot works.
  return [circle[0], insertVal, ...circle.slice(1)];
}
