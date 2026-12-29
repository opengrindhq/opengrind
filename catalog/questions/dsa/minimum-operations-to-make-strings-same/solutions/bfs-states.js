function minOperations(initial, target) {
    if ([...initial].sort().join('') !== [...target].sort().join('')) return -1;
    const n = initial.length;
    const dist = new Map([[initial, 0]]);
    const queue = [initial];
    let head = 0;
    while (head < queue.length) {
        const cur = queue[head++];
        const moves = dist.get(cur);
        if (cur === target) return moves;
        const farther = moves + 1; // what a new string costs when reached from here
        const blank = cur.indexOf('_');
        for (const step of [-2, -1, 1, 2]) {
            const j = blank + step;
            if (j < 0 || j >= n) continue;
            const land = cur[j];
            if (Math.abs(step) === 2) {
                const over = cur[blank + step / 2];
                if (over === land) continue; // a jump needs two different letters
            }
            const s = cur.split('');
            [s[blank], s[j]] = [s[j], s[blank]];
            const nxt = s.join('');
            if (!dist.has(nxt)) {
                dist.set(nxt, farther);
                queue.push(nxt);
            }
        }
    }
    return -1;
}
