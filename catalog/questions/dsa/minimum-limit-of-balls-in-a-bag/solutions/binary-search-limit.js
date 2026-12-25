/**
 * @param {number[]} nums
 * @param {number} maxOperations
 * @return {number}
 */
function minimumSize(nums, maxOperations) {
    let low = 1, high = 1;
    for (const bag of nums) high = Math.max(high, bag);
    while (low < high) {
        const mid = Math.floor((low + high) / 2);
        const needed = splitsNeeded(nums, mid);
        if (needed <= maxOperations) high = mid;  // mid fits, so every bigger limit does too; mid may still be the smallest
        else low = mid + 1;  // mid needs too many splits, so every smaller limit does too
    }
    return low;
}

// A bag cut into pieces of at most limit balls needs (bag - 1) / limit splits, rounded down.
function splitsNeeded(nums, limit) {
    let total = 0;
    for (const bag of nums) total += Math.floor((bag - 1) / limit);
    return total;
}
