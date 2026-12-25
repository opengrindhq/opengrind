/**
 * @param {number[]} nums
 * @return {number}
 */
function findNumbers(nums) {
    let total = 0;
    for (const number of nums) {
        let rest = number;
        let digits = 0;
        while (rest > 0) {
            rest = Math.floor(rest / 10);
            digits++;
        }
        if (digits % 2 === 0) {
            total++;
        }
    }
    return total;
}
