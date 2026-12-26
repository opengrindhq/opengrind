function canChange(start, target) {
  const n = start.length;
  let i = 0;
  let j = 0;
  while (true) {
    while (i < n && start[i] === "_") i++;
    while (j < n && target[j] === "_") j++;
    if (i === n || j === n) return i === n && j === n;
    const piece = start[i];
    if (piece !== target[j]) return false;
    // An L can only move left and an R can only move right.
    if (piece === "L" && i < j) return false;
    if (piece === "R" && i > j) return false;
    i++;
    j++;
  }
}
