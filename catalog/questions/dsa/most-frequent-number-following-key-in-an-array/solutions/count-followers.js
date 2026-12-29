function mostFrequent(nums, key) {
    const counts = new Map();
    for (let i = 0; i + 1 < nums.length; i++) {  // the last number has nothing after it
        const number = nums[i], follower = nums[i + 1];
        if (number === key) {
            const times = (counts.get(follower) || 0) + 1;
            counts.set(follower, times);
        }
    }
    let best = -1, most = 0;
    for (const [value, count] of counts) {
        if (count > most) {
            best = value;
            most = count;
        }
    }
    return best;
}
