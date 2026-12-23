/**
 * @param {number[]} nums
 * @return {number[]}
 */
function singleNumber(nums) {
    const counts = new Map();
    for (const value of nums) {
        const copies = (counts.get(value) ?? 0) + 1;
        counts.set(value, copies);
    }
    const out = [];
    for (const [value, count] of counts) {
        if (count === 1) {
            out.push(value);
        }
    }
    return out;
}
