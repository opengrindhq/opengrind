function chocolateWinner(stacks) {
    const left = [...stacks];
    let pointer = 0;
    let turn = 0;
    while (true) {
        const player = turn % 2 === 0 ? "Alice" : "Bob";
        if (left[pointer] === 0) return player === "Alice" ? "Bob" : "Alice";
        left[pointer]--;
        turn++;
        pointer = (pointer + 1) % left.length;
    }
}
