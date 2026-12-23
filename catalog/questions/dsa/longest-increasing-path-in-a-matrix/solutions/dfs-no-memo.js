/**
 * @param {number[][]} matrix
 * @return {number}
 */
function longestIncreasingPath(matrix) {
    const m = matrix.length, n = matrix[0].length;
    const moves = [[1, 0], [-1, 0], [0, 1], [0, -1]];

    // The longest path that starts at (i, j), which holds value, found by trying every larger neighbour, with no memory.
    function walk(i, j, value) {
        let best = 1;
        for (const move of moves) {
            const a = i + move[0], b = j + move[1];
            if (a >= 0 && a < m && b >= 0 && b < n && matrix[a][b] > value) {
                best = Math.max(best, 1 + walk(a, b, matrix[a][b]));
            }
        }
        return best;
    }

    let longest = 1;
    for (let r = 0; r < m; r++) {
        for (let c = 0; c < n; c++) {
            const length = walk(r, c, matrix[r][c]);
            const before = longest;
            longest = Math.max(before, length);
        }
    }
    return longest;
}
