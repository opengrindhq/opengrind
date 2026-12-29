/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function countExcellentPairs(nums, k) {
    const distinct = new Set(nums);
    const counts = new Array(31).fill(0);
    for (const value of distinct) {
        const ones = value.toString(2).split("").filter((bit) => bit === "1").length;
        counts[ones]++;
    }
    // Only the groups that hold a value can make a pair.
    const groups = [];
    for (let ones = 0; ones < 31; ones++) {
        if (counts[ones] > 0) {
            groups.push(ones);
        }
    }
    let total = 0;
    for (const a of groups) {
        for (const b of groups) {
            // The OR and AND of two values together carry the same 1 bits as the two values themselves.
            const score = a + b;
            const pairs = counts[a] * counts[b];
            if (score >= k) {
                total += pairs;
            }
        }
    }
    return total;
}
