function lastRemaining(n) {
  let row = Array.from({ length: n }, (_, i) => i + 1);
  let fromLeft = true;
  while (row.length > 1) {
    const size = row.length;
    if (fromLeft) row = row.filter((_, i) => i % 2 === 1);
    else row = row.filter((_, i) => (size - 1 - i) % 2 === 1);
    fromLeft = !fromLeft;
  }
  return row[0];
}
