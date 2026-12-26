const NONE = 0; // every value is at least 1

// The dominant value of places start to end - 1.
function dominantOf(nums, start, end) {
    const counts = new Map();
    for (let k = start; k < end; k++) counts.set(nums[k], (counts.get(nums[k]) || 0) + 1);
    for (const [value, count] of counts) {
        if (2 * count > end - start) return value;
    }
    return NONE;
}

function minimumIndex(nums) {
    const n = nums.length;
    for (let i = 0; i < n - 1; i++) {
        const leftDominant = dominantOf(nums, 0, i + 1);
        const rightDominant = dominantOf(nums, i + 1, n);
        if (leftDominant !== NONE && leftDominant === rightDominant) return i;
    }
    return -1;
}
