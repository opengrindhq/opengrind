/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function splitArray(nums, k) {
    // Keep adding to the open part. Start a new one only when the next number would push it over the cap.
    function fill(cap) {
        const parts = [[]];
        let current = 0;
        for (const x of nums) {
            const grown = current + x;
            if (grown > cap) {
                parts.push([x]);
                current = x;
            } else {
                parts[parts.length - 1].push(x);
                current = grown;
            }
        }
        return parts;
    }

    // The largest number has to sit in some part, so no smaller cap can hold.
    const largest = Math.max(...nums);
    for (let cap = largest; ; cap++) {
        const parts = fill(cap);
        const needed = parts.length;
        if (needed <= k) {
            return cap;
        }
    }
}
