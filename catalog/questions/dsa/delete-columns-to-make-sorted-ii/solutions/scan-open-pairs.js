/**
 * @param {string[]} strs
 * @return {number}
 */
function minDeletionSize(strs) {
    const n = strs.length, m = strs[0].length;
    const open = new Array(n - 1).fill(true);  // open[i]: words i and i + 1 are not yet in order
    let deleted = 0;
    for (let c = 0; c < m; c++) {
        let breaks = false;
        for (let i = 0; i + 1 < n; i++)
            if (open[i] && strs[i][c] > strs[i + 1][c]) breaks = true;
        if (breaks) {
            deleted++;
            continue;
        }
        for (let i = 0; i + 1 < n; i++)
            if (strs[i][c] < strs[i + 1][c]) open[i] = false;
    }
    return deleted;
}
