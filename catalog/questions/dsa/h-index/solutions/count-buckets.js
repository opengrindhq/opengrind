function hIndex(citations) {
    const n = citations.length;
    const buckets = new Array(n + 1).fill(0);
    for (const c of citations) buckets[Math.min(c, n)]++;
    let reached = 0;
    for (let h = n; h >= 0; h--) {
        reached += buckets[h];
        if (reached >= h) return h;
    }
    return 0;
}
