function heightAfterDeletions(parent, deleted) {
    const n = parent.length;
    const gone = new Array(n).fill(false);
    for (const d of deleted) gone[d] = true;
    let best = 0;
    for (let v = 0; v < n; v++) {
        if (gone[v]) continue;
        let count = 0, u = v;
        while (u !== -1) {
            if (!gone[u]) count++;
            u = parent[u];
        }
        best = Math.max(best, count);
    }
    return best;
}
