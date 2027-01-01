function countGreater(counts, k) {
    const ordered = [...counts].sort((a, b) => a - b);
    let total = 0;
    for (let i = ordered.length - 1; i >= 0; i--) {
        const c = ordered[i];
        if (c <= k) break;
        total++;
    }
    return total;
}
