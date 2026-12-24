function snakesAndLadders(board) {
  const n = board.length;
  const target = n * n;
  const destination = (square) => {
    const row = Math.floor((square - 1) / n); // row counts up from the bottom
    let col = (square - 1) % n;
    if (row % 2 === 1) col = n - 1 - col; // every second row runs right to left
    const fromTop = n - 1 - row;
    const value = board[fromTop][col];
    return value === -1 ? square : value;
  };
  const dist = new Array(target + 1).fill(-1);
  dist[1] = 0;
  const order = [1];
  for (let head = 0; head < order.length; head++) {
    const cur = order[head];
    if (cur === target) return dist[cur];
    const rolls = dist[cur] + 1;
    const reach = Math.min(cur + 6, target);
    for (let nxt = cur + 1; nxt <= reach; nxt++) {
      const after = destination(nxt); // at most one snake or ladder per roll
      if (dist[after] === -1) {
        dist[after] = rolls;
        order.push(after);
      }
    }
  }
  return -1;
}
