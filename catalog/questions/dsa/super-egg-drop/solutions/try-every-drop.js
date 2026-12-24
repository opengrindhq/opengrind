/**
 * @param {number} k
 * @param {number} n
 * @return {number}
 */
function superEggDrop(k, n) {
    const INF = 1e9;
    // worst[e][f]: fewest drops that always settle f floors with e eggs
    const worst = Array.from({ length: k + 1 }, () => new Array(n + 1).fill(INF));
    for (let e = 0; e <= k; e++) worst[e][0] = 0;
    for (let e = 1; e <= k; e++) {
        for (let f = 1; f <= n; f++) {
            let best = INF;
            // Drop from floor x: x - 1 floors are left if the egg breaks, f - x if it survives.
            for (let x = 1; x <= f; x++) {
                const ifBreaks = worst[e - 1][x - 1];
                const ifSurvives = worst[e][f - x];
                const worse = Math.max(ifBreaks, ifSurvives);
                best = Math.min(best, worse);
            }
            worst[e][f] = best + 1;
        }
    }
    return worst[k][n];
}
