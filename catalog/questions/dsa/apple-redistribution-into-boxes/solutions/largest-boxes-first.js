function minimumBoxes(apple, capacity) {
  const need = apple.reduce((a, b) => a + b, 0);
  const boxes = [...capacity].sort((a, b) => b - a);
  let held = 0;
  let count = 0;
  for (const size of boxes) {
    if (held >= need) break;
    held += size;
    count++;
  }
  return count;
}
