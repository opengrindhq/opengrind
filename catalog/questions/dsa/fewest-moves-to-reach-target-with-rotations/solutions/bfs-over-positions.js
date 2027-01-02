/**
 * @param {number[][]} grid
 * @return {number}
 */
function minimumMoves(grid) {
    const n = grid.length;
    const isFree = (r, c) => r >= 0 && r < n && c >= 0 && c < n && grid[r][c] === 0;
    // A position is the snake's upper-left cell (r, c), and up: 0 when it lies flat, 1 when it stands.
    // moves[up][r][c] is the number of moves to reach that position, or -1 if it is not reached yet.
    const moves = [0, 1].map(() => Array.from({length: n}, () => new Array(n).fill(-1)));
    const queue = [[0, 0, 0]];
    moves[0][0][0] = 0;
    for (let head = 0; head < queue.length; head++) {
        const [r, c, up] = queue[head];
        const count = moves[up][r][c];
        if (r === n - 1 && c === n - 2 && up === 0) return count;
        const options = [];
        if (up === 1) {
            if (isFree(r, c + 1) && isFree(r + 1, c + 1)) {
                options.push([r, c + 1, 1]); // slide right
                options.push([r, c, 0]); // turn flat
            }
            if (isFree(r + 2, c)) options.push([r + 1, c, 1]); // slide down
        } else {
            if (isFree(r, c + 2)) options.push([r, c + 1, 0]); // slide right
            if (isFree(r + 1, c) && isFree(r + 1, c + 1)) {
                options.push([r + 1, c, 0]); // slide down
                options.push([r, c, 1]); // turn upright
            }
        }
        for (const [nr, nc, nup] of options) {
            if (moves[nup][nr][nc] < 0) {
                moves[nup][nr][nc] = count + 1;
                queue.push([nr, nc, nup]);
            }
        }
    }
    return -1;
}
