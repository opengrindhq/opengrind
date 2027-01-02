function maxFrequencyScore(nums, k) {
    const a = [...nums].sort((x, y) => x - y);
    const n = a.length;
    const prefix = new Array(n + 1).fill(0);  // prefix[i] is the sum of the first i values
    for (let i = 0; i < n; i++) prefix[i + 1] = prefix[i] + a[i];
    let best = 0, left = 0;
    for (let right = 0; right < n; right++) {
        let size;
        while (true) {
            // moving every value in a[left..right] to the middle one is the cheapest way to equalise them
            size = right - left + 1;
            const mid = Math.floor((left + right) / 2);
            const target = a[mid];
            const before = mid - left;
            const after = right - mid;
            // what the values before and after the middle add up to
            const low = prefix[mid] - prefix[left];
            const high = prefix[right + 1] - prefix[mid + 1];
            const up = target * before - low;
            const down = high - target * after;
            const cost = up + down;
            if (cost <= k) break;
            left++;
        }
        best = Math.max(best, size);
    }
    return best;
}
