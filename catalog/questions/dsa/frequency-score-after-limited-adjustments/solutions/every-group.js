function maxFrequencyScore(nums, k) {
    const a = [...nums].sort((x, y) => x - y);
    const n = a.length;
    let best = 0;
    for (let left = 0; left < n; left++) {
        let size = 0;
        for (let right = left; right < n; right++) {
            // The cheapest level for a[left..right] is its middle value.
            const target = a[Math.floor((left + right) / 2)];
            let cost = 0;
            for (let i = left; i <= right; i++) cost += Math.abs(a[i] - target);
            if (cost > k) break;  // a wider group never costs less
            size = right - left + 1;
        }
        best = Math.max(best, size);
    }
    return best;
}
