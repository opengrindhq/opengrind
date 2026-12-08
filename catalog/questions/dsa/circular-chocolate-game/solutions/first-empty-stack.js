function chocolateWinner(stacks) {
    let first = 0;
    for (let i = 1; i < stacks.length; i++) {
        if (stacks[i] < stacks[first]) first = i;
    }
    const turn = stacks[first] * stacks.length + first;
    return turn % 2 === 1 ? "Alice" : "Bob";
}
