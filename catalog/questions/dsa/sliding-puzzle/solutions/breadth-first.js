function slidingPuzzle(board) {
    const start = board[0].concat(board[1]).join("");
    const goal = "123450";
    // The cells next to each cell, numbered 0 to 5 across the top row and then the bottom row.
    const neighbours = [[1, 3], [0, 2, 4], [1, 5], [0, 4], [1, 3, 5], [2, 4]];
    const steps = new Map([[start, 0]]);
    const pending = [start];
    for (let head = 0; head < pending.length; head++) {
        const state = pending[head];
        if (state === goal) return steps.get(state);
        const zero = state.indexOf("0");
        for (const other of neighbours[zero]) {
            const next = state.split("");
            [next[zero], next[other]] = [next[other], next[zero]];
            const nextKey = next.join("");
            if (!steps.has(nextKey)) {
                steps.set(nextKey, steps.get(state) + 1);
                pending.push(nextKey);
            }
        }
    }
    return -1;
}
