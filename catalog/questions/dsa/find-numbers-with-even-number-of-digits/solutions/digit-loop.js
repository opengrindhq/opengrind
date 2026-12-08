/**
 * @param {number[]} nums
 * @return {number}
 */
function findNumbers(nums) {
    let total = 0;
    for (let value of nums) {
        let digits = 0;
        while (value > 0) {
            value = Math.floor(value / 10);
            digits++;
        }
        if (digits % 2 === 0) {
            total++;
        }
    }
    return total;
}
