function maxSumDivThree(nums) {
    // Try every subset, and keep the largest sum that divides by three.
    const n = nums.length;
    let best = 0;
    for (let mask = 0; mask < 2 ** n; mask++) {
        // Bit i of mask says whether nums[i] is taken.
        const taken = [];
        let total = 0;
        for (let i = 0; i < n; i++) {
            if (Math.floor(mask / 2 ** i) % 2 === 1) {
                taken.push(nums[i]);
                total += nums[i];
            }
        }
        const left = total % 3;
        if (left === 0 && total > best) best = total;
    }
    return best;
}
