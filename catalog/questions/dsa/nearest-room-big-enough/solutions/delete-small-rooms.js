/**
 * @param {number[][]} rooms
 * @param {number[][]} queries
 * @return {number[]}
 */
function closestRoom(rooms, queries) {
    const n = rooms.length;
    const byId = rooms.map((room) => [room[0], room[1]]).sort((x, y) => x[0] - y[0]);
    const ids = byId.map((room) => room[0]);
    const bySize = byId.map((_, i) => i).sort((x, y) => byId[x][1] - byId[y][1]);
    // Gap g is the place just before room g; gap n is past the last room.
    // right[g] leads to the first gap at or after g with a room still present on its right, or to n.
    // left[g] leads to the last gap at or before g with a room still present on its left, or to 0.
    const right = [], left = [];
    for (let i = 0; i <= n; i++) {
        right.push(i);
        left.push(i);
    }
    const findRoot = (parent, x) => {
        while (parent[x] !== x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    };
    const lowerBound = (key) => {
        let lo = 0, hi = n;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (ids[mid] < key) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    };
    const qorder = queries.map((_, i) => i).sort((x, y) => queries[x][1] - queries[y][1]);
    const answers = new Array(queries.length).fill(-1);
    let removed = 0;
    for (const qi of qorder) {
        const preferred = queries[qi][0], need = queries[qi][1];
        while (removed < n && byId[bySize[removed]][1] < need) {
            const p = bySize[removed];
            right[p] = p + 1;
            left[p + 1] = p;
            removed++;
        }
        const pos = lowerBound(preferred);
        const r = findRoot(right, pos);
        let bestId = -1, bestDist = -1;
        if (r < n) {
            const dr = ids[r] - preferred;
            bestId = ids[r];
            bestDist = dr;
        }
        const k = findRoot(left, pos);
        if (k > 0) {
            const dl = preferred - ids[k - 1];
            if (bestId === -1 || dl <= bestDist) {
                bestId = ids[k - 1];
                bestDist = dl;
            }
        }
        answers[qi] = bestId;
    }
    return answers;
}
