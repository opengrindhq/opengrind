function countPathsWithXorValue(grid, k) {
  const MOD = 1000000007;
  const m = grid.length, n = grid[0].length;
  let above = null;  // the finished counts for the row above
  for (let r = 0; r < m; r++) {
    const current = [];
    for (let j = 0; j < n; j++) {
      const g = grid[r][j];
      const ways = new Array(16).fill(0);  // ways[x]: paths to this cell whose XOR is x
      if (r === 0 && j === 0) {
        ways[g] = 1;
      } else {
        for (let x = 0; x < 16; x++) {
          if (r > 0) ways[x ^ g] = (ways[x ^ g] + above[j][x]) % MOD;
          if (j > 0) ways[x ^ g] = (ways[x ^ g] + current[j - 1][x]) % MOD;
        }
      }
      current.push(ways);
    }
    above = current;
  }
  return above[n - 1][k];
}
