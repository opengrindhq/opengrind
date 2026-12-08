function maxFrequencyScore(nums, k) {
    const a = [...nums].sort((x, y) => x - y);
    const n = a.length;
    const prefix = new Array(n + 1).fill(0);
    for (let i = 0; i < n; i++) prefix[i + 1] = prefix[i] + a[i];
    const cost = (left, right) => {
        const mid = Math.floor((left + right) / 2);
        const target = a[mid];
        return target * (mid - left) - (prefix[mid] - prefix[left])
            + (prefix[right + 1] - prefix[mid + 1]) - target * (right - mid);
    };
    let best = 0, left = 0;
    for (let right = 0; right < n; right++) {
        while (cost(left, right) > k) left++;
        best = Math.max(best, right - left + 1);
    }
    return best;
}
