function topKFrequent(nums, k) {
    const counts = new Map();
    for (const value of nums) {
        const count = (counts.get(value) || 0) + 1;
        counts.set(value, count);
    }
    const ranked = [...counts.keys()].sort((a, b) => counts.get(b) - counts.get(a));
    return ranked.slice(0, k);
}
