/**
 * @param {number[][]} queries
 * @return {boolean[]}
 */
function getResults(queries) {
    let top = 2;
    for (const q of queries) top = Math.max(top, q[1] + 2);
    let size = 1;
    while (size < top) size *= 2;
    const first = new Array(2 * size).fill(-1);
    const last = new Array(2 * size).fill(-1);
    const widest = new Array(2 * size).fill(0);

    function putObstacle(pos) {
        let i = pos + size;
        first[i] = pos;
        last[i] = pos;
        for (i = Math.floor(i / 2); i > 0; i = Math.floor(i / 2)) {
            const left = 2 * i, right = 2 * i + 1;
            if (first[left] < 0) {
                first[i] = first[right]; last[i] = last[right]; widest[i] = widest[right];
            } else if (first[right] < 0) {
                first[i] = first[left]; last[i] = last[left]; widest[i] = widest[left];
            } else {
                first[i] = first[left];
                last[i] = last[right];
                widest[i] = Math.max(widest[left], widest[right], first[right] - last[left]);
            }
        }
    }

    // The start of the line behaves like an obstacle at 0.
    let spot = 0;
    putObstacle(spot);
    const results = [];
    for (const q of queries) {
        if (q[0] === 1) {
            spot = q[1];
            putObstacle(spot);
            continue;
        }
        const x = q[1], block = q[2];
        const leftNodes = [], rightNodes = [];
        let lo = size, hi = x + 1 + size;
        while (lo < hi) {
            if (lo & 1) leftNodes.push(lo++);
            if (hi & 1) rightNodes.push(--hi);
            lo >>= 1;
            hi >>= 1;
        }
        const nodes = leftNodes.concat(rightNodes.reverse());
        // best is the widest piece so far, and end is the last obstacle so far.
        let best = 0, end = -1;
        for (const node of nodes) {
            if (first[node] < 0) continue;
            best = Math.max(best, widest[node]);
            if (end >= 0) {
                const gap = first[node] - end;
                best = Math.max(best, gap);
            }
            end = last[node];
        }
        // The last piece runs from the last obstacle up to x.
        const tail = x - end;
        results.push(Math.max(best, tail) >= block);
    }
    return results;
}
