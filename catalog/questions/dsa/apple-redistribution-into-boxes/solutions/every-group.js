function minimumBoxes(apple, capacity) {
  const need = apple.reduce((a, b) => a + b, 0);
  const m = capacity.length;
  for (let count = 1; count <= m; count++) {
    const group = Array.from({ length: count }, (_, box) => box);
    do {
      let held = 0;
      for (const box of group) held += capacity[box];
      if (held >= need) return count;
    } while (nextGroup(group, m));
  }
  return m;
}

// Moves group on to the next choice of the same number of boxes, or returns false after the last one.
function nextGroup(group, m) {
  const count = group.length;
  let i = count - 1;
  while (i >= 0 && group[i] === m - count + i) i--;
  if (i < 0) return false;
  group[i]++;
  for (let j = i + 1; j < count; j++) group[j] = group[j - 1] + 1;
  return true;
}
