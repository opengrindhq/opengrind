function divideIntoIncreasing(nums, k) {
    const counts = new Map();
    let most = 0;
    for (const x of nums) {
        const c = (counts.get(x) || 0) + 1;
        counts.set(x, c);
        most = Math.max(most, c);
    }
    return most * k <= nums.length ? "YES" : "NO";
}
