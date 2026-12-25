/**
 * @param {number[]} cells
 * @param {number} n
 * @return {number[]}
 */
function prisonAfterNDays(cells, n) {
    let state = cells.slice();
    for (let day = 0; day < n; day++) {
        // A separate row for the new day, so every cell reads yesterday's values.
        const nextState = new Array(state.length).fill(0);
        for (let i = 1; i + 1 < state.length; i++) {
            const left = state[i - 1];
            const right = state[i + 1];
            nextState[i] = left === right ? 1 : 0;
        }
        state = nextState;
    }
    return state;
}
