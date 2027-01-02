function longestBalanced(nums) {
    // Each list of starts keeps a head index, so dropping its first start takes constant time.
    const starts = new Map([['0,0', { items: [0], head: 0 }]]);
    const last = new Map();
    const counts = [0, 0, 0];
    let low = 0, best = 0;
    for (let r = 0; r < nums.length; r++) {
        const cat = nums[r][0], val = nums[r][1];
        if (last.has(val)) {
            const earlier = last.get(val);
            low = Math.max(low, earlier + 1);
        }
        last.set(val, r);
        counts[cat]++;
        const end = r + 1;
        const gaps = (counts[1] - counts[0]) + ',' + (counts[2] - counts[0]);
        if (!starts.has(gaps)) starts.set(gaps, { items: [], head: 0 });
        const same = starts.get(gaps);
        while (same.head < same.items.length && same.items[same.head] < low) same.head++;
        let length = 0;
        if (same.head < same.items.length) {
            const start = same.items[same.head];
            length = end - start;
            best = Math.max(best, length);
        }
        same.items.push(end);
    }
    return best;
}
