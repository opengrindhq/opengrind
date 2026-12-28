function sumGame(num) {
  const half = num.length / 2;
  const total = countMarks(num);
  const solved = new Map();

  function countMarks(state) {
    return state.split("?").length - 1;
  }

  function sumsDiffer(state) {
    let gap = 0;
    for (let i = 0; i < state.length; i++) {
      gap += i < half ? Number(state[i]) : -Number(state[i]);
    }
    return gap !== 0;
  }

  function aliceWins(state) {
    if (!state.includes("?")) return sumsDiffer(state);
    if (solved.has(state)) return solved.get(state);
    const aliceTurn = (total - countMarks(state)) % 2 === 0;
    let best = !aliceTurn;
    for (let spot = 0; spot < state.length && best !== aliceTurn; spot++) {
      if (state[spot] !== "?") continue;
      for (let digit = 0; digit < 10; digit++) {
        const after = state.slice(0, spot) + digit + state.slice(spot + 1);
        const wins = aliceWins(after);
        if (wins === aliceTurn) {
          best = wins;
          break;
        }
      }
    }
    solved.set(state, best);
    return best;
  }

  return aliceWins(num);
}
