function minAbsDifference(nums, goal) {
    const half = Math.floor(nums.length / 2);
    const left = subsetSums(nums, 0, half);
    const right = subsetSums(nums, half, nums.length);
    left.sort();
    right.sort();
    let best = Math.abs(goal);
    let i = 0, j = right.length - 1;
    while (i < left.length && j >= 0) {
        const fromLeft = left[i], fromRight = right[j];
        const total = fromLeft + fromRight;
        const gap = Math.abs(total - goal);
        best = Math.min(best, gap);
        if (total < goal) {
            i++;
        } else if (total > goal) {
            j--;
        } else {
            break;
        }
    }
    return best;
}

// Every subset sum of nums[from..to), in a typed array so sort() compares numbers.
function subsetSums(nums, from, to) {
    const sums = new Float64Array(1 << (to - from));
    let size = 1;
    for (let i = from; i < to; i++) {
        for (let j = 0; j < size; j++) sums[size + j] = sums[j] + nums[i];
        size *= 2;
    }
    return sums;
}
