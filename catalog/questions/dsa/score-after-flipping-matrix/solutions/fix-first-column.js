function matrixScore(grid) {
  const m = grid.length, n = grid[0].length;
  const flip = [];
  for (let i = 0; i < m; i++) {
    // A row that starts with 0 is flipped, so the first column becomes all ones.
    flip.push(grid[i][0] === 0 ? 1 : 0);
  }
  let total = 0;
  for (let j = 0; j < n; j++) {
    let asIs = 0;
    for (let i = 0; i < m; i++) asIs += grid[i][j] ^ flip[i];
    const ifFlipped = m - asIs;
    // Flipping the whole column turns its ones into zeros, so keep whichever side has more ones.
    const ones = Math.max(asIs, ifFlipped);
    const place = 1 << (n - 1 - j);
    const gain = ones * place;
    total += gain;
  }
  return total;
}
