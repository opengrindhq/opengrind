function count(list) {
    const counts = new Map();
    for (const x of list) counts.set(x, (counts.get(x) || 0) + 1);
    return [...counts.entries()];
}

function assignRewards(points, values) {
    const groups = count(points).sort((a, b) => a[0] - b[0]);
    const pool = count(values);
    const chosen = new Map();
    let prev = -1;
    for (const [score, players] of groups) {
        let best = -1;
        for (let j = 0; j < pool.length; j++) {
            const [value, copies] = pool[j];
            if (value > prev && copies >= players) {
                if (best === -1 || value < pool[best][0]) best = j;
            }
        }
        if (best === -1) return [];
        prev = pool[best][0];
        chosen.set(score, prev);
    }
    const result = points.map(p => chosen.get(p));
    return result;
}
