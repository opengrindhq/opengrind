function countMatchingSubarrays(nums, pattern) {
    const n = nums.length, m = pattern.length;
    const steps = [];
    for (let i = 0; i + 1 < n; i++) {
        steps.push(nums[i + 1] > nums[i] ? 1 : nums[i + 1] < nums[i] ? -1 : 0);
    }

    const fail = new Array(m).fill(0);
    let k = 0;
    for (let i = 1; i < m; i++) {
        while (k > 0 && pattern[i] !== pattern[k]) {
            k = fail[k - 1];
        }
        if (pattern[i] === pattern[k]) {
            k++;
        }
        fail[i] = k;
    }

    let count = 0;
    k = 0;
    for (const step of steps) {
        while (k > 0 && step !== pattern[k]) {
            k = fail[k - 1];
        }
        if (step === pattern[k]) {
            k++;
        }
        if (k === m) {
            count++;
            k = fail[k - 1];
        }
    }
    return count;
}
