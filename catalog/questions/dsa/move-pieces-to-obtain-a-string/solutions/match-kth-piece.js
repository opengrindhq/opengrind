function canChange(start, target) {
  const n = target.length;
  // The cells of start that hold a piece, from left to right.
  const starts = [];
  for (let idx = 0; idx < n; idx++) {
    if (start[idx] !== "_") starts.push(idx);
  }
  for (let k = 0; k < starts.length; k++) {
    const i = starts[k];
    // Scan target from the front for the piece with the same number.
    let seen = -1;
    let j = -1;
    for (let idx = 0; idx < n; idx++) {
      if (target[idx] !== "_") {
        seen++;
        if (seen === k) {
          j = idx;
          break;
        }
      }
    }
    const piece = start[i];
    if (j === -1 || piece !== target[j]) return false;
    // An L can only move left and an R can only move right.
    if (piece === "L" && i < j) return false;
    if (piece === "R" && i > j) return false;
  }
  let pieces = 0;
  for (const ch of target) {
    if (ch !== "_") pieces++;
  }
  return pieces === starts.length;
}
