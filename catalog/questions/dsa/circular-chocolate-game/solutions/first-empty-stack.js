function chocolateWinner(stacks) {
    let first = 0;
    let fewest = stacks[0];
    for (let i = 1; i < stacks.length; i++) {
        if (stacks[i] < fewest) {
            first = i;
            fewest = stacks[i];
        }
    }
    const lapTurns = fewest * stacks.length;
    const turn = lapTurns + first;
    const winner = turn % 2 === 1 ? "Alice" : "Bob";
    return winner;
}
