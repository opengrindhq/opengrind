function unequalTriplets(nums) {
    const n = nums.length;
    let count = 0;
    for (let i = 0; i < n - 2; i++) {
        const first = nums[i];
        for (let j = i + 1; j < n - 1; j++) {
            const second = nums[j];
            for (let k = j + 1; k < n; k++) {
                const third = nums[k];
                if (first !== second && first !== third && second !== third) {
                    count++;
                }
            }
        }
    }
    return count;
}
