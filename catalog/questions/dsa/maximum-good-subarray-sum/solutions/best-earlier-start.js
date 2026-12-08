/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function maximumSubarraySum(nums, k) {
    const lowest = new Map();  // value -> smallest running total seen just before an element with that value
    let prefix = 0, best = 0, found = false;
    for (const x of nums) {
        for (const partner of [x - k, x + k]) {
            if (lowest.has(partner)) {
                const total = prefix + x - lowest.get(partner);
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
