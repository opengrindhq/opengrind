function numberOfSubarrays(nums) {
    let total = 0;
    const n = nums.length;
    for (let i = 0; i < n; i++) {
        const first = nums[i];
        let largest = first;
        for (let j = i; j < n; j++) {
            const last = nums[j];
            largest = Math.max(largest, last);
            const counts = first === largest && last === largest;
            if (counts) {
                total++;
            }
        }
    }
    return total;
}
