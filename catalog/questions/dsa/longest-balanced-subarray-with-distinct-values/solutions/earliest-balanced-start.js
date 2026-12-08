function longestBalanced(nums) {
    const starts = new Map();
    const last = new Map();
    const queueFor = (key) => {
        if (!starts.has(key)) starts.set(key, { items: [], head: 0 });
        return starts.get(key);
    };
    queueFor('0,0').items.push(0);
    const counts = [0, 0, 0];
    let low = 0, best = 0;
    for (let r = 0; r < nums.length; r++) {
        const cat = nums[r][0], val = nums[r][1];
        if (last.has(val)) low = Math.max(low, last.get(val) + 1);
        last.set(val, r);
        counts[cat]++;
        const q = queueFor((counts[1] - counts[0]) + ',' + (counts[2] - counts[0]));
        while (q.head < q.items.length && q.items[q.head] < low) q.head++;
        if (q.head < q.items.length) best = Math.max(best, r + 1 - q.items[q.head]);
        q.items.push(r + 1);
    }
    return best;
}
