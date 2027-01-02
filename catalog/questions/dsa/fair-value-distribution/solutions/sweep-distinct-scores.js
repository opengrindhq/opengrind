function countUp(list) {
    const counts = new Map();
    for (const x of list) counts.set(x, (counts.get(x) || 0) + 1);
    return [...counts.entries()].sort((a, b) => a[0] - b[0]);
}

function assignRewards(points, values) {
    const groups = countUp(points);
    const pool = countUp(values);
    const chosen = new Map();
    let prev = -1, j = 0;
    for (const [score, players] of groups) {
        while (j < pool.length) {
            const [value, copies] = pool[j];
            if (value > prev && copies >= players) break;
            j++;
        }
        if (j === pool.length) return [];
        prev = pool[j][0];
        chosen.set(score, prev);
        j++;
    }
    const result = points.map(p => chosen.get(p));
    return result;
}
