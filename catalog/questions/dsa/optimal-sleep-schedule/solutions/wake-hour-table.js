function maxGoodWakeups(hours, low, high, sleeps) {
    let best = new Array(hours).fill(-1);
    best[0] = 0;
    for (const a of sleeps) {
        const next = new Array(hours).fill(-1);
        for (let w = 0; w < hours; w++) {
            if (best[w] < 0) continue;
            for (const s of [a, a - 1]) {
                const nw = (w + s) % hours;
                const gain = nw >= low && nw <= high ? 1 : 0;
                next[nw] = Math.max(next[nw], best[w] + gain);
            }
        }
        best = next;
    }
    return Math.max(...best);
}
