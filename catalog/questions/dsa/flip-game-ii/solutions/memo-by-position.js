function canWin(currentState) {
  const memo = new Map();

  function moverWins(state) {
    if (memo.has(state)) return memo.get(state);
    let result = false;
    for (let i = 0; i + 1 < state.length; i++) {
      if (state[i] === "+" && state[i + 1] === "+") {
        const after = state.slice(0, i) + "--" + state.slice(i + 2);
        const otherWins = moverWins(after);
        if (!otherWins) {
          result = true;
          break;
        }
      }
    }
    memo.set(state, result);
    return result;
  }

  return moverWins(currentState);
}
