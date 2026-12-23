/**
 * @param {number[]} nums
 * @return {number}
 */
function singleNumber(nums) {
    for (const x of nums) {
        let count = 0;
        for (const y of nums) {
            if (y === x) count++;
        }
        if (count === 1) return x;
    }
}
