/**
 * @param {number[]} nums
 * @param {number} value
 * @return {number}
 */
function findSmallestInteger(nums, value) {
    const count = new Array(value).fill(0);
    for (const x of nums) {
        count[((x % value) + value) % value]++;
    }
    let k = 0;
    while (count[k % value] > 0) {
        count[k % value]--;
        k++;
    }
    return k;
}
