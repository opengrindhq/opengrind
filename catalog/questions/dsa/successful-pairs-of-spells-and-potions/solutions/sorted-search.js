function successfulPairs(spells, potions, success) {
    const ordered = [...potions].sort((a, b) => a - b);
    const m = ordered.length;
    const counts = [];
    for (const spell of spells) {
        // Find the first potion, in strength order, whose product with this spell reaches the target.
        let lo = 0, hi = m;
        while (lo < hi) {
            const mid = Math.floor((lo + hi) / 2);
            const product = spell * ordered[mid];
            if (product >= success) hi = mid;
            else lo = mid + 1;
        }
        counts.push(m - lo);
    }
    return counts;
}
