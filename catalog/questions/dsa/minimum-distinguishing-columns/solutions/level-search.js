function minDistinguishingColumns(strings) {
    const n = strings.length, k = strings[0].length;
    const masks = new Array(k).fill(0n);
    let everyone = 0n;
    let bit = 0;
    for (let i = 0; i < n; i++)
        for (let j = i + 1; j < n; j++) {
            for (let c = 0; c < k; c++)
                if (strings[i][c] !== strings[j][c]) masks[c] |= 1n << BigInt(bit);
            everyone |= 1n << BigInt(bit);
            bit++;
        }
    const columns = [...new Set(masks.filter(m => m !== 0n))];
    const seen = new Set([everyone]);
    let level = [everyone];
    let steps = 0;
    while (true) {
        steps++;
        const nxt = [];
        for (const s of level)
            for (const m of columns) {
                const t = s & ~m;
                if (t === 0n) return steps;
                if (t !== s && !seen.has(t)) {
                    seen.add(t);
                    nxt.push(t);
                }
            }
        level = nxt;
    }
}
