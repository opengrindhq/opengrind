/**
 * @param {number} m
 * @param {number} n
 * @return {number}
 */
function uniquePaths(m, n) {
    // How many routes run from this cell to the finish.
    function routes(row, col) {
        if (row === m - 1 && col === n - 1) return 1;  // the finish: one route, which stops here
        let total = 0;
        let move;
        if (row + 1 < m) {
            move = "down";
            total += routes(row + 1, col);
        }
        if (col + 1 < n) {
            move = "right";
            total += routes(row, col + 1);
        }
        return total;
    }

    const answer = routes(0, 0);  // the start's count is every route
    return answer;
}
