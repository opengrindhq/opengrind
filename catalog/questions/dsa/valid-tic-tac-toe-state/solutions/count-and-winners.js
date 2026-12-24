function validTicTacToe(board) {
  const flat = board.join("");
  let xCount = 0, oCount = 0;
  for (const c of flat) {
    if (c === "X") xCount++;
    else if (c === "O") oCount++;
  }
  // X moves first, so X has as many marks as O, or one more.
  if (xCount !== oCount && xCount !== oCount + 1) return false;
  const lines = [[0, 1, 2], [3, 4, 5], [6, 7, 8], [0, 3, 6], [1, 4, 7], [2, 5, 8], [0, 4, 8], [2, 4, 6]];
  let xWins = false, oWins = false;
  for (const [a, b, c] of lines) {
    const who = flat[a];
    const full = who !== " " && who === flat[b] && who === flat[c];
    if (full) {
      if (who === "X") xWins = true;
      else oWins = true;
    }
  }
  if (xWins && oWins) return false;
  if (xWins && xCount !== oCount + 1) return false;
  if (oWins && xCount !== oCount) return false;
  return true;
}
