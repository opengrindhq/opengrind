function topKFrequent(nums, k) {
    const counts = new Map();
    for (const value of nums) {
        const count = (counts.get(value) || 0) + 1;
        counts.set(value, count);
    }
    const buckets = Array.from({ length: nums.length + 1 }, () => []);
    for (const [value, count] of counts) buckets[count].push(value);
    const result = [];
    for (let count = nums.length; count >= 1 && result.length < k; count--) {
        for (const value of buckets[count]) {
            if (result.length < k) result.push(value);
        }
    }
    return result;
}
