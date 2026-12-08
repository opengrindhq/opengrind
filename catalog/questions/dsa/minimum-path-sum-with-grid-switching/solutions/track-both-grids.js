/**
 * @param {number[][]} grid1
 * @param {number[][]} grid2
 * @param {number} switch_cost
 * @return {number}
 */
function minSwitchingPathSum(grid1, grid2, switch_cost) {
    const INF = 1e15;
    const rows = grid1.length, cols = grid1[0].length;
    let prev0 = new Array(cols).fill(INF), prev1 = new Array(cols).fill(INF);
    let cur0 = new Array(cols).fill(INF), cur1 = new Array(cols).fill(INF);
    for (let r = 0; r < rows; r++) {
        for (let c = 0; c < cols; c++) {
            let h0, h1;
            if (r === 0 && c === 0) {
                h0 = grid1[0][0];
                h1 = INF;
            } else {
                const up0 = r > 0 ? prev0[c] : INF;
                const up1 = r > 0 ? prev1[c] : INF;
                const left0 = c > 0 ? cur0[c - 1] : INF;
                const left1 = c > 0 ? cur1[c - 1] : INF;
                h0 = Math.min(up0, left0) + grid1[r][c];
                h1 = Math.min(up1, left1) + grid2[r][c];
            }
            cur0[c] = Math.min(h0, h1 + switch_cost);
            cur1[c] = Math.min(h1, h0 + switch_cost);
        }
        [prev0, cur0] = [cur0, prev0];
        [prev1, cur1] = [cur1, prev1];
    }
    return Math.min(prev0[cols - 1], prev1[cols - 1]);
}
