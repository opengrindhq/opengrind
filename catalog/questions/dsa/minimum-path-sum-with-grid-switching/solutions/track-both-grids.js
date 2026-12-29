/**
 * @param {number[][]} grid1
 * @param {number[][]} grid2
 * @param {number} switch_cost
 * @return {number}
 */
function minSwitchingPathSum(grid1, grid2, switch_cost) {
    const rows = grid1.length, cols = grid1[0].length;
    const INF = 1e9;  // more than any path can cost
    // The cheapest totals for the row above, standing in grid 1 and in grid 2.
    let above1 = new Array(cols).fill(INF);
    let above2 = new Array(cols).fill(INF);
    for (let r = 0; r < rows; r++) {
        const best1 = new Array(cols).fill(INF);
        const best2 = new Array(cols).fill(INF);
        for (let c = 0; c < cols; c++) {
            let arrive1, arrive2;
            if (r === 0 && c === 0) {
                arrive1 = grid1[0][0];  // the path starts in grid 1
                arrive2 = INF;
            } else {
                const up1 = above1[c], up2 = above2[c];
                const left1 = c > 0 ? best1[c - 1] : INF;
                const left2 = c > 0 ? best2[c - 1] : INF;
                const before1 = Math.min(up1, left1);
                const before2 = Math.min(up2, left2);
                arrive1 = before1 + grid1[r][c];
                arrive2 = before2 + grid2[r][c];
            }
            // Switching on this cell costs switch_cost and charges nothing more.
            const switch1 = arrive2 + switch_cost;
            const switch2 = arrive1 + switch_cost;
            best1[c] = Math.min(arrive1, switch1);
            best2[c] = Math.min(arrive2, switch2);
        }
        above1 = best1;
        above2 = best2;
    }
    return Math.min(above1[cols - 1], above2[cols - 1]);
}
