function findRotation(mat, target) {
  const n = mat.length;
  let current = mat;
  for (let turn = 0; turn < 4; turn++) {
    if (JSON.stringify(current) === JSON.stringify(target)) return true;
    const turned = [];
    for (let i = 0; i < n; i++) {
      const row = [];
      for (let j = 0; j < n; j++) {
        // Row i of the turned grid is column i of the old one, read from the bottom up.
        const source = n - 1 - j;
        row.push(current[source][i]);
      }
      turned.push(row);
    }
    current = turned;
  }
  return false;
}
