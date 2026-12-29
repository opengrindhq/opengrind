/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function countExcellentPairs(nums, k) {
    const countOnes = (number) => number.toString(2).split("").filter((bit) => bit === "1").length;
    const values = [...new Set(nums)].sort((x, y) => x - y);
    let total = 0;
    for (let i = 0; i < values.length; i++) {
        for (let j = 0; j < values.length; j++) {
            const a = values[i];
            const b = values[j];
            const either = a | b;
            const both = a & b;
            const eitherOnes = countOnes(either);
            const bothOnes = countOnes(both);
            const score = eitherOnes + bothOnes;
            if (score >= k) {
                total++;
            }
        }
    }
    return total;
}
