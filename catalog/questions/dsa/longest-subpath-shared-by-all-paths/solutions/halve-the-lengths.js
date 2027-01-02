/**
 * @param {number} n
 * @param {number[][]} paths
 * @return {number}
 */
function longestCommonSubpath(n, paths) {
    let shortest = Infinity;
    for (const p of paths) shortest = Math.min(shortest, p.length);
    let lo = 0, hi = shortest;
    while (lo < hi) {
        const mid = Math.floor((lo + hi + 1) / 2);
        let common = null;
        for (const path of paths) {
            // A Set compares arrays by identity, so each run is kept as text.
            const runs = new Set();
            for (let i = 0; i + mid <= path.length; i++) {
                runs.add(path.slice(i, i + mid).join(","));
            }
            common = common === null ? runs : new Set([...common].filter((run) => runs.has(run)));
        }
        if (common.size > 0) lo = mid;
        else hi = mid - 1;
    }
    return lo;
}
