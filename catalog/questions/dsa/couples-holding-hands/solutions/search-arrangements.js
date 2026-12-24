/**
 * @param {number[]} row
 * @return {number}
 */
function minSwapsCouples(row) {
    const n = row.length;
    // A row is kept in the map as text, since two equal arrays are not the same key.
    const dist = new Map([[row.join(","), 0]]);
    const queue = [row.slice()];
    for (let head = 0; head < queue.length; head++) {
        const state = queue[head];
        const swaps = dist.get(state.join(","));
        // The partner of person p is p ^ 1, since couple c is people 2c and 2c + 1.
        let settled = true;
        for (let seat = 0; seat < n; seat += 2) {
            if (state[seat + 1] !== (state[seat] ^ 1)) settled = false;
        }
        if (settled) return swaps;
        // Try every swap of two seats from this row.
        for (let i = 0; i < n; i++) {
            for (let j = i + 1; j < n; j++) {
                const nxt = state.slice();
                [nxt[i], nxt[j]] = [nxt[j], nxt[i]];
                const key = nxt.join(",");
                if (!dist.has(key)) {
                    dist.set(key, swaps + 1);
                    queue.push(nxt);
                }
            }
        }
    }
    return -1;
}
