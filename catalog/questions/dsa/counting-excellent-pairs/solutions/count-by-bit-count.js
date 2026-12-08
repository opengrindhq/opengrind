/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function countExcellentPairs(nums, k) {
    const distinct = new Set(nums);
    const counts = new Array(31).fill(0);
    for (const value of distinct) {
        counts[value.toString(2).split("").filter((bit) => bit === "1").length]++;
    }
    let total = 0;
    for (let a = 0; a < 31; a++) {
        for (let b = 0; b < 31; b++) {
            // The OR and AND of two values together carry the same 1 bits as the two values themselves.
            if (a + b >= k) {
                total += counts[a] * counts[b];
            }
        }
    }
    return total;
}
