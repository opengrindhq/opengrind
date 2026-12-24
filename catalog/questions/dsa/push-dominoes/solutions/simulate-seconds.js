/**
 * @param {string} dominoes
 * @return {string}
 */
function pushDominoes(dominoes) {
    let state = dominoes;
    while (true) {
        // Every fall in this second is judged by the line as it stood at the start of it.
        const cells = state.split("");
        for (let i = 0; i < state.length; i++) {
            if (state[i] !== ".") continue;
            const fromLeft = i > 0 && state[i - 1] === "R";
            const fromRight = i < state.length - 1 && state[i + 1] === "L";
            if (fromLeft && !fromRight) cells[i] = "R";
            else if (fromRight && !fromLeft) cells[i] = "L";
        }
        const after = cells.join("");
        if (after === state) return state;
        state = after;
    }
}
