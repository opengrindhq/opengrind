/**
 * @param {number[]} nums
 * @param {number} maxOperations
 * @return {number}
 */
function minimumSize(nums, maxOperations) {
    // The largest bag as the limit needs no split, so some limit always fits.
    for (let limit = 1; ; limit++) {
        // A bag cut into pieces of at most limit balls needs (bag - 1) / limit splits, rounded down.
        let needed = 0;
        for (const bag of nums) needed += Math.floor((bag - 1) / limit);
        if (needed <= maxOperations) return limit;
    }
}
