function flowerGame(n, m) {
  // win[x][y]: the player about to move wins with x flowers on one side and y on the other.
  const win = Array.from({ length: n + 1 }, () => new Array(m + 1).fill(false));
  let count = 0;
  for (let x = 0; x <= n; x++) {
    for (let y = 0; y <= m; y++) {
      const total = x + y; // flowers left
      let wins = false; // none left: the other player has just taken the last one
      if (total > 0) {
        // One flower goes, from either side. The move is good if the other player then loses.
        wins = (x > 0 && !win[x - 1][y]) || (y > 0 && !win[x][y - 1]);
      }
      win[x][y] = wins;
      if (x >= 1 && y >= 1 && wins) count++;
    }
  }
  return count;
}
