/**
 * @param {number[][]} grid
 * @return {number}
 */
function minimumMoves(grid) {
    const n = grid.length;
    const unreachable = 2 * n * n + 1; // more moves than there are positions
    let best = unreachable;
    const isFree = (r, c) => r >= 0 && r < n && c >= 0 && c < n && grid[r][c] === 0;

    // Follow every route on from here. `move` is how the snake got here, after `count` moves.
    function follow(r, c, pose, move, count) {
        if (r === n - 1 && c === n - 2) {
            const length = count; // only a flat snake fits here: this is the goal
            best = Math.min(best, length);
            return;
        }
        let tip, pair;
        if (pose === "flat") {
            tip = isFree(r, c + 2); // the cell a slide right needs
            pair = isFree(r + 1, c) && isFree(r + 1, c + 1); // the cells a slide down or a turn needs
        } else {
            tip = isFree(r + 2, c); // the cell a slide down needs
            pair = isFree(r, c + 1) && isFree(r + 1, c + 1); // the cells a slide right or a turn needs
        }
        if (!tip && !pair) return; // stuck
        if (pose === "flat") {
            if (tip) follow(r, c + 1, "flat", "right", count + 1);
            if (pair) follow(r + 1, c, "flat", "down", count + 1);
        } else {
            if (pair) follow(r, c + 1, "up", "right", count + 1);
            if (tip) follow(r + 1, c, "up", "down", count + 1);
        }
        // turning straight back wastes two moves
        if (pair && move !== "turn") follow(r, c, pose === "flat" ? "up" : "flat", "turn", count + 1);
    }

    follow(0, 0, "flat", "start", 0);
    return best === unreachable ? -1 : best;
}
