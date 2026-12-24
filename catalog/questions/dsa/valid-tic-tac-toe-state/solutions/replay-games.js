function validTicTacToe(board) {
  const target = board.join("");
  const lines = [[0, 1, 2], [3, 4, 5], [6, 7, 8], [0, 3, 6], [1, 4, 7], [2, 5, 8], [0, 4, 8], [2, 4, 6]];
  const seen = new Set();
  const todo = [" ".repeat(9)];
  while (todo.length > 0) {
    const state = todo.pop();
    if (seen.has(state)) continue;
    seen.add(state);
    if (state === target) return true;
    const won = lines.some(([a, b, c]) => state[a] !== " " && state[a] === state[b] && state[a] === state[c]);
    if (won) continue; // the game is over: no more marks
    let xCount = 0, oCount = 0;
    for (const c of state) {
      if (c === "X") xCount++;
      else if (c === "O") oCount++;
    }
    const mark = xCount === oCount ? "X" : "O";
    for (let i = 0; i < 9; i++) {
      if (state[i] === " ") todo.push(state.slice(0, i) + mark + state.slice(i + 1));
    }
  }
  return false;
}
