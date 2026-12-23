/**
 * @param {number} n
 * @return {string[][]}
 */
function solveNQueens(n) {
    const boards = [];
    const columns = new Array(n).fill(0); // columns[row] is that row's queen

    function clashes() {
        for (let i = 0; i < n; i++) {
            for (let j = i + 1; j < n; j++) {
                const apart = Math.abs(columns[i] - columns[j]);
                if (apart === 0 || apart === j - i) return true;
            }
        }
        return false;
    }

    while (true) {
        if (!clashes()) {
            boards.push(columns.map((c) => '.'.repeat(c) + 'Q' + '.'.repeat(n - c - 1)));
        }
        // The next combination: count up, with the last row turning fastest.
        let row = n - 1;
        while (row >= 0 && columns[row] === n - 1) columns[row--] = 0;
        if (row < 0) return boards;
        columns[row]++;
    }
}
