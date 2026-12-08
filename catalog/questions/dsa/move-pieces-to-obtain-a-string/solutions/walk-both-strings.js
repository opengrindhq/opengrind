function canChange(start, target) {
  const n = start.length;
  let i = 0;
  let j = 0;
  while (true) {
    while (i < n && start[i] === "_") i++;
    while (j < n && target[j] === "_") j++;
    if (i === n || j === n) return i === n && j === n;
    if (start[i] !== target[j]) return false;
    if (start[i] === "L" && i < j) return false;
    if (start[i] === "R" && i > j) return false;
    i++;
    j++;
  }
}
