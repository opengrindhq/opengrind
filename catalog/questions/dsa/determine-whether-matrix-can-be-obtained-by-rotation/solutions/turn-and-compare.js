function findRotation(mat, target) {
  const n = mat.length;
  let current = mat;
  for (let turn = 0; turn < 4; turn++) {
    if (JSON.stringify(current) === JSON.stringify(target)) return true;
    const next = [];
    for (let i = 0; i < n; i++) {
      const row = [];
      for (let j = 0; j < n; j++) {
        row.push(current[n - 1 - j][i]);
      }
      next.push(row);
    }
    current = next;
  }
  return false;
}
