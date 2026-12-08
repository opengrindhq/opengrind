function minOperations(initial, target) {
    if ([...initial].sort().join('') !== [...target].sort().join('')) return -1;
    const n = initial.length;
    const dist = new Map([[initial, 0]]);
    const queue = [initial];
    let head = 0;
    while (head < queue.length) {
        const cur = queue[head++];
        const d0 = dist.get(cur);
        if (cur === target) return d0;
        const blank = cur.indexOf('_');
        for (const step of [-2, -1, 1, 2]) {
            const j = blank + step;
            if (j < 0 || j >= n) continue;
            if (Math.abs(step) === 2 && cur[blank + step / 2] === cur[j]) continue;
            const s = cur.split('');
            [s[blank], s[j]] = [s[j], s[blank]];
            const nxt = s.join('');
            if (!dist.has(nxt)) {
                dist.set(nxt, d0 + 1);
                queue.push(nxt);
            }
        }
    }
    return -1;
}
