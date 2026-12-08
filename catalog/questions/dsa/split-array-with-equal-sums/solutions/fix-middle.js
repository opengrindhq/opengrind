function splitArrayWithEqualSums(nums) {
    const n = nums.length;
    const prefix = new Array(n + 1).fill(0);
    for (let index = 0; index < n; index++) {
        prefix[index + 1] = prefix[index] + nums[index];
    }
    const total = prefix[n];
    for (let mid = 3; mid < n - 3; mid++) {
        const leftSums = new Set();
        for (let left = 1; left < mid - 1; left++) {
            if (prefix[left] === prefix[mid] - prefix[left + 1]) {
                leftSums.add(prefix[left]);
            }
        }
        if (leftSums.size === 0) continue;
        for (let right = mid + 2; right < n - 1; right++) {
            const third = prefix[right] - prefix[mid + 1];
            const fourth = total - prefix[right + 1];
            if (third === fourth && leftSums.has(third)) return true;
        }
    }
    return false;
}
