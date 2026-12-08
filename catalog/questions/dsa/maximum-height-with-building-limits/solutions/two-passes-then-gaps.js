/**
 * @param {number} n
 * @param {number[][]} restrictions
 * @return {number}
 */
function maxBuilding(n, restrictions) {
    const limits = [[1, 0], ...restrictions].sort((a, b) => a[0] - b[0]);
    const m = limits.length;
    const ids = limits.map((x) => x[0]);
    const caps = limits.map((x) => x[1]);
    for (let k = 1; k < m; k++) caps[k] = Math.min(caps[k], caps[k - 1] + ids[k] - ids[k - 1]);
    for (let k = m - 2; k >= 0; k--) caps[k] = Math.min(caps[k], caps[k + 1] + ids[k + 1] - ids[k]);
    let best = caps[m - 1] + (n - ids[m - 1]);
    for (let k = 0; k + 1 < m; k++) {
        best = Math.max(best, Math.floor((caps[k] + caps[k + 1] + ids[k + 1] - ids[k]) / 2));
    }
    return best;
}
