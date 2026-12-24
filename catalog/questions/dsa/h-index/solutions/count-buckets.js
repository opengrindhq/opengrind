function hIndex(citations) {
    const n = citations.length;
    const buckets = new Array(n + 1).fill(0);
    for (const c of citations) {
        const bucket = Math.min(c, n); // h never goes above n, so a larger count can share the top bucket
        buckets[bucket]++;
    }
    let reached = 0; // papers with at least h citations
    for (let h = n; h >= 0; h--) {
        reached += buckets[h];
        if (reached >= h) return h;
    }
    return 0;
}
