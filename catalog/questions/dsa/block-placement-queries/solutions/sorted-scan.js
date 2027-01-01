/**
 * @param {number[][]} queries
 * @return {boolean[]}
 */
function getResults(queries) {
    const obstacles = [];
    const results = [];
    for (const query of queries) {
        if (query[0] === 1) {
            let lo = 0, hi = obstacles.length;
            while (lo < hi) {
                const mid = (lo + hi) >> 1;
                if (obstacles[mid] < query[1]) lo = mid + 1;
                else hi = mid;
            }
            obstacles.splice(lo, 0, query[1]);
            continue;
        }
        const x = query[1], block = query[2];
        // Each piece is where it starts, where it ends and its length.
        const pieces = [];
        let start = 0;
        for (const spot of obstacles) {
            if (spot >= x) break;
            pieces.push([start, spot, spot - start]);
            start = spot;
        }
        pieces.push([start, x, x - start]);
        let widest = 0;
        for (const piece of pieces) widest = Math.max(widest, piece[2]);
        const fits = widest >= block;
        results.push(fits);
    }
    return results;
}
