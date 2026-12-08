function assignRewards(points, values) {
    const need = new Map();
    for (const p of points) need.set(p, (need.get(p) || 0) + 1);
    const pool = new Map();
    for (const v of values) pool.set(v, (pool.get(v) || 0) + 1);
    const avail = [...pool.entries()].sort((a, b) => a[0] - b[0]);
    const scores = [...need.keys()].sort((a, b) => a - b);
    const chosen = new Map();
    let prev = -1, j = 0;
    for (const score of scores) {
        const k = need.get(score);
        while (j < avail.length && (avail[j][0] <= prev || avail[j][1] < k)) j++;
        if (j === avail.length) return [];
        prev = avail[j][0];
        chosen.set(score, prev);
        j++;
    }
    return points.map(p => chosen.get(p));
}
