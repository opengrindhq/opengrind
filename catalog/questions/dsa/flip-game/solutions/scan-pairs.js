function generatePossibleNextStates(currentState) {
  const states = [];
  for (let i = 0; i + 1 < currentState.length; i++) {
    if (currentState[i] === "+" && currentState[i + 1] === "+") {
      states.push(currentState.slice(0, i) + "--" + currentState.slice(i + 2));
    }
  }
  return states;
}
