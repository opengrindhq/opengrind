function countZerosBetweenOnes(nums, queries) {
    const result = [];
    for (const [l, r] of queries) {
        let seenOne = false;
        let waiting = 0;
        let count = 0;
        for (let i = l; i <= r; i++) {
            let added = 0;
            if (nums[i] === 1) {
                // Every waiting zero now has a 1 on both sides.
                added = waiting;
                count += added;
                waiting = 0;
                seenOne = true;
            } else if (seenOne) {
                waiting++;
            }
        }
        result.push(count);
    }
    return result;
}
