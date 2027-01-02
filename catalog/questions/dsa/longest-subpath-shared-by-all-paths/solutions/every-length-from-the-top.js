/**
 * @param {number} n
 * @param {number[][]} paths
 * @return {number}
 */
function longestCommonSubpath(n, paths) {
    let shortest = Infinity;
    for (const p of paths) shortest = Math.min(shortest, p.length);
    for (let length = shortest; length > 0; length--) {
        let common = null;
        for (const path of paths) {
            // A Set compares arrays by identity, so each run is kept as text.
            const runs = new Set();
            for (let i = 0; i + length <= path.length; i++) {
                runs.add(path.slice(i, i + length).join(","));
            }
            common = common === null ? runs : new Set([...common].filter((run) => runs.has(run)));
        }
        if (common.size > 0) return length;
    }
    return 0;
}
