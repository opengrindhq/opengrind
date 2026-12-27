/**
 * @param {string[]} strs
 * @return {number}
 */
function minDeletionSize(strs) {
    const n = strs.length, m = strs[0].length;
    const tied = new Array(n - 1).fill(true);  // tied[i]: words i and i + 1 match on every column kept so far
    let deleted = 0;
    for (let c = 0; c < m; c++) {
        let breaks = false;
        for (let i = 0; i + 1 < n; i++) {
            const upper = strs[i][c], lower = strs[i + 1][c];
            if (tied[i] && upper > lower) {
                breaks = true;
                break;
            }
        }
        if (breaks) {
            deleted++;
            continue;
        }
        for (let i = 0; i + 1 < n; i++)
            if (strs[i][c] < strs[i + 1][c]) tied[i] = false;
    }
    return deleted;
}
