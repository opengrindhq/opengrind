/**
 * @param {string} s
 * @return {number}
 */
function minimumMoves(s) {
    const n = s.length;

    // Fewest moves that turn every cell of `row` into O.
    function fewest(row) {
        const x = row.indexOf("X");
        if (x === -1) return 0;
        let best = n;
        // Every move that covers the first X and stays inside the string.
        for (let start = Math.max(0, x - 2); start <= Math.min(x, n - 3); start++) {
            const painted = row.slice(0, start) + "OOO" + row.slice(start + 3);
            const after = fewest(painted); // moves still needed after this one
            const count = after + 1;
            best = Math.min(best, count);
        }
        return best;
    }

    const result = fewest(s);
    return result;
}
