function topKStream(nums, k) {
    const out = [];
    for (let end = 1; end <= nums.length; end++) {
        const counts = new Map();
        for (let i = 0; i < end; i++) {
            counts.set(nums[i], (counts.get(nums[i]) || 0) + 1);
        }
        const ranked = [...counts.keys()];
        ranked.sort((a, b) => counts.get(b) - counts.get(a) || a - b);
        out.push(ranked.slice(0, k));
    }
    return out;
}
