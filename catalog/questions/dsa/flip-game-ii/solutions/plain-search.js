function canWin(currentState) {
  function moverWins(state) {
    for (let i = 0; i + 1 < state.length; i++) {
      if (state[i] === "+" && state[i + 1] === "+") {
        const after = state.slice(0, i) + "--" + state.slice(i + 2);
        const otherWins = moverWins(after);
        if (!otherWins) return true;
      }
    }
    return false;
  }

  return moverWins(currentState);
}
