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
        if (splitsNeeded(nums, mid) <= maxOperations) high = mid;
        else low = mid + 1;
    }
    return low;
}

// A bag of size a split into pieces of at most limit needs (a - 1) / limit splits, rounded down.
function splitsNeeded(nums, limit) {
    let total = 0;
    for (const bag of nums) total += Math.floor((bag - 1) / limit);
    return total;
}
