function minReverseOperations(n, p, banned, k) {
    const blocked = new Set(banned);
    const dist = new Array(n).fill(-1);
    dist[p] = 0;
    const queue = [p];
    for (let head = 0; head < queue.length; head++) {
        const q = queue[head];
        const moves = dist[q] + 1;
        // Blocks of k cells that hold q start at every s in this range.
        for (let s = Math.max(0, q - k + 1); s <= Math.min(q, n - k); s++) {
            const end = s + k - 1;
            const t = s + end - q;  // where the 1 lands: as far from the block's end as q is from its start
            if (!blocked.has(t) && dist[t] === -1) {
                dist[t] = moves;
                queue.push(t);
            }
        }
    }
    return dist;
}
