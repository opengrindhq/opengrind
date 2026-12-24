function slidingPuzzle(board) {
    // A board is written as six digits: the top row, then the bottom row.
    const start = board[0].concat(board[1]).join("");
    const goal = "123450";
    // The cells next to each cell, numbered 0 to 5 across the top row and then the bottom row.
    const neighbours = [[1, 3], [0, 2, 4], [1, 5], [0, 4], [1, 3, 5], [2, 4]];
    const steps = new Map([[start, 0]]);
    const waiting = [start];
    // The front of the line moves along the array, so nothing is shifted.
    for (let front = 0; front < waiting.length; front++) {
        const state = waiting[front];
        if (state === goal) return steps.get(state);
        const zero = state.indexOf("0");
        for (const other of neighbours[zero]) {
            const cells = state.split("");
            [cells[zero], cells[other]] = [cells[other], cells[zero]];
            const nxt = cells.join("");
            if (!steps.has(nxt)) {
                steps.set(nxt, steps.get(state) + 1);
                waiting.push(nxt);
            }
        }
    }
    return -1;
}
