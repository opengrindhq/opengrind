function majorityElement(nums) {
    const n = nums.length;
    const counts = new Map();
    for (const value of nums) {
        const count = (counts.get(value) ?? 0) + 1;
        counts.set(value, count);
    }
    const result = [];
    for (const [value, count] of counts) {
        const tripled = 3 * count;
        if (tripled > n) result.push(value);
    }
    return result;
}
