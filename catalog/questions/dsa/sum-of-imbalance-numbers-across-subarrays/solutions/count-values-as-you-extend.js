function sumImbalanceNumbers(nums) {
    const n = nums.length;
    let total = 0;
    for (let start = 0; start < n; start++) {
        const present = new Array(n + 2).fill(false);
        let distinct = 0;
        let adjacent = 0;
        for (let end = start; end < n; end++) {
            const value = nums[end];
            if (!present[value]) {
                present[value] = true;
                distinct++;
                if (present[value - 1]) adjacent++;
                if (present[value + 1]) adjacent++;
            }
            const gaps = distinct - 1 - adjacent;
            total += gaps;
        }
    }
    return total;
}
