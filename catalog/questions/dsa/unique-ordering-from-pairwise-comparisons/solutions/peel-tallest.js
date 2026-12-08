function isUniqueOrder(n, relations) {
    const tallerThan = Array.from({length: n}, () => []);
    const above = new Array(n).fill(0);
    for (const [a, b] of relations) {
        tallerThan[a].push(b);
        above[b]++;
    }
    const ready = [];
    for (let p = 0; p < n; p++) {
        if (above[p] === 0) ready.push(p);
    }
    let placed = 0;
    while (ready.length > 0) {
        if (ready.length > 1) return false;
        const p = ready.pop();
        placed++;
        for (const q of tallerThan[p]) {
            above[q]--;
            if (above[q] === 0) ready.push(q);
        }
    }
    return placed === n;
}
