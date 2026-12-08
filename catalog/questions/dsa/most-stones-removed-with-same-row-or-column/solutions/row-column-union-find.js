function removeStones(stones) {
  // Rows use indices 0 to 10000; columns are shifted up by COLUMN_OFFSET.
  const COLUMN_OFFSET = 10001;
  const parent = Array.from({ length: 2 * COLUMN_OFFSET }, (_, i) => i);
  const find = (x) => {
    while (parent[x] !== x) {
      parent[x] = parent[parent[x]];
      x = parent[x];
    }
    return x;
  };
  const touched = new Array(parent.length).fill(false);
  for (const [x, y] of stones) {
    const row = x, col = COLUMN_OFFSET + y;
    touched[row] = true;
    touched[col] = true;
    const a = find(row), b = find(col);
    if (a !== b) {
      parent[a] = b;
    }
  }
  let groups = 0;
  for (let i = 0; i < parent.length; i++) {
    if (touched[i] && find(i) === i) {
      groups++;
    }
  }
  return stones.length - groups;
}
