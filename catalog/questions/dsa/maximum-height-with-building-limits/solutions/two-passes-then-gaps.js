/**
 * @param {number} n
 * @param {number[][]} restrictions
 * @return {number}
 */
function maxBuilding(n, restrictions) {
    // Building 1 is fixed at height 0, so it joins the limits as well.
    const limits = [[1, 0], ...restrictions].sort((a, b) => a[0] - b[0]);
    const m = limits.length;
    const ids = limits.map((x) => x[0]);
    const caps = limits.map((x) => x[1]);
    // A cap may be no more than its left neighbor's cap plus the distance between them, and the same from the right.
    for (let i = 1; i < m; i++) {
        const climb = ids[i] - ids[i - 1];
        const fromLeft = caps[i - 1] + climb;
        caps[i] = Math.min(caps[i], fromLeft);
    }
    for (let j = m - 2; j >= 0; j--) {
        const back = ids[j + 1] - ids[j];
        const fromRight = caps[j + 1] + back;
        caps[j] = Math.min(caps[j], fromRight);
    }
    // After the last cap the row can climb to the end. Between two caps it peaks where their slopes meet.
    let best = caps[m - 1] + (n - ids[m - 1]);
    for (let k = 0; k + 1 < m; k++) {
        const leftCap = caps[k], rightCap = caps[k + 1];
        const gap = ids[k + 1] - ids[k];
        const peak = Math.floor((leftCap + rightCap + gap) / 2);
        best = Math.max(best, peak);
    }
    return best;
}
