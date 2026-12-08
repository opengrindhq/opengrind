/**
 * @param {number[][]} grid
 * @return {number[]}
 */
function findBall(grid) {
    const rows = grid.length, cols = grid[0].length;
    const answer = [];
    for (let start = 0; start < cols; start++) {
        let col = start;
        for (let row = 0; row < rows; row++) {
            const step = grid[row][col];
            const nxt = col + step;
            // Stuck: the ball would leave past a side wall, or the mirror it enters sends it straight back.
            if (nxt < 0 || nxt >= cols || grid[row][nxt] !== step) {
                col = -1;
                break;
            }
            col = nxt;
        }
        answer.push(col);
    }
    return answer;
}
