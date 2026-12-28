/**
 * @param {number[]} nums
 * @return {number}
 */
function sumDigitDifferences(nums) {
    const n = nums.length;
    const width = String(nums[0]).length;
    const square = n * n;  // every number set against every number, itself included
    let total = 0;
    let power = 1;
    for (let pos = 0; pos < width; pos++) {
        const counts = new Array(10).fill(0);
        for (const x of nums) {
            counts[Math.floor(x / power) % 10]++;
        }
        let same = 0;
        for (const c of counts) same += c * c;
        const differ = (square - same) / 2;  // the square holds each pair twice
        total += differ;
        power *= 10;
    }
    return total;
}
