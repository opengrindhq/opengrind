function maximumValueSum(board) {
  const m = board.length, n = board[0].length;
  const cands = [];
  for (let r = 0; r < m; r++) {
    const cols = Array.from({ length: n }, (_, c) => c);
    cols.sort((a, b) => board[r][b] - board[r][a]);
    for (let k = 0; k < 3; k++) cands.push([board[r][cols[k]], r, cols[k]]);
  }
  cands.sort((a, b) => b[0] - a[0]);
  const L = cands.length;
  let best = 0;
  let found = false;
  for (let i = 0; i < L; i++) {
    const [vi, ri, ci] = cands[i];
    if (found && 3 * vi <= best) break;
    for (let j = i + 1; j < L; j++) {
      const [vj, rj, cj] = cands[j];
      if (found && vi + 2 * vj <= best) break;
      if (rj === ri || cj === ci) continue;
      for (let k = j + 1; k < L; k++) {
        const [vk, rk, ck] = cands[k];
        if (rk === ri || rk === rj || ck === ci || ck === cj) continue;
        const total = vi + vj + vk;
        if (!found || total > best) {
          best = total;
          found = true;
        }
        break;
      }
    }
  }
  return best;
}
