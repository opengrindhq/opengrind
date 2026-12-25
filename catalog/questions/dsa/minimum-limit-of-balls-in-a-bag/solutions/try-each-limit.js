/**
 * @param {number[]} nums
 * @param {number} maxOperations
 * @return {number}
 */
function minimumSize(nums, maxOperations) {
    let limit = 1;
    while (true) {
        // A bag cut into pieces of at most limit balls needs (bag - 1) / limit splits, rounded down.
        let needed = 0;
        for (const bag of nums) needed += Math.floor((bag - 1) / limit);
        if (needed <= maxOperations) return limit;
        limit++;  // by the largest bag no split is needed, which always fits
    }
}
