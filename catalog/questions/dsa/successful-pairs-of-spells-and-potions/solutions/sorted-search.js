function successfulPairs(spells, potions, success) {
    const ordered = [...potions].sort((a, b) => a - b);
    const m = ordered.length;
    return spells.map((spell) => {
        // Find the first potion, in strength order, whose product with this spell reaches the target.
        let lo = 0, hi = m;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (spell * ordered[mid] >= success) hi = mid;
            else lo = mid + 1;
        }
        return m - lo;
    });
}
