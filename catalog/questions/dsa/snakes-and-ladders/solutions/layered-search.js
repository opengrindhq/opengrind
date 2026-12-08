function snakesAndLadders(board) {
  const n = board.length;
  const target = n * n;
  const destination = (square) => {
    const row = Math.floor((square - 1) / n);
    let col = (square - 1) % n;
    if (row % 2 === 1) col = n - 1 - col;
    const value = board[n - 1 - row][col];
    return value === -1 ? square : value;
  };
  const dist = new Array(target + 1).fill(-1);
  dist[1] = 0;
  const order = [1];
  for (let head = 0; head < order.length; head++) {
    const cur = order[head];
    if (cur === target) return dist[cur];
    for (let nxt = cur + 1; nxt <= Math.min(cur + 6, target); nxt++) {
      const after = destination(nxt);
      if (dist[after] === -1) {
        dist[after] = dist[cur] + 1;
        order.push(after);
      }
    }
  }
  return -1;
}
