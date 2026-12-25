/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function maximumSubarraySum(nums, k) {
    const lowest = new Map();  // each value a run can start with, and the lowest running total just before such a start
    let prefix = 0, best = 0, found = false;
    for (const x of nums) {
        for (const partner of [x - k, x + k]) {
            if (lowest.has(partner)) {
                const before = lowest.get(partner);
                const total = prefix + x - before;  // the sum of the run from that start to here
                if (!found || total > best) {
                    best = total;
                    found = true;
                }
            }
        }
        if (!lowest.has(x) || prefix < lowest.get(x)) lowest.set(x, prefix);
        prefix += x;
    }
    return found ? best : 0;
}
