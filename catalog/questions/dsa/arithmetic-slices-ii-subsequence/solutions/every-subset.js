/**
 * @param {number[]} nums
 * @return {number}
 */
function numberOfArithmeticSlices(nums) {
    const n = nums.length;
    let count = 0;
    // Try every set of at least three positions, and keep the ones whose values are in equal steps.
    for (let size = 3; size <= n; size++) {
        const picked = Array.from({ length: size }, (_, k) => k);
        do {
            if (equalSteps(nums, picked)) {
                count++;
            }
        } while (nextSet(picked, n));
    }
    return count;
}

function equalSteps(nums, picked) {
    const first = nums[picked[1]] - nums[picked[0]];
    for (let k = 1; k + 1 < picked.length; k++) {
        const step = nums[picked[k + 1]] - nums[picked[k]];
        if (step !== first) {
            return false;
        }
    }
    return true;
}

// Move to the next set of positions of the same size, or return false after the last one.
function nextSet(picked, n) {
    const size = picked.length;
    let k = size - 1;
    while (k >= 0 && picked[k] === n - size + k) {
        k--;
    }
    if (k < 0) {
        return false;
    }
    picked[k]++;
    for (let later = k + 1; later < size; later++) {
        picked[later] = picked[later - 1] + 1;
    }
    return true;
}
