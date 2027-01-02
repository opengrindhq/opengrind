/**
 * @param {number[]} nums
 * @param {number} value
 * @return {number}
 */
function findSmallestInteger(nums, value) {
    const count = new Array(value).fill(0);
    for (const x of nums) {
        const group = ((x % value) + value) % value;
        count[group]++;
    }
    let k = 0;
    let needed = 0;
    while (count[needed] > 0) {
        count[needed]--;
        k++;
        needed = k % value;
    }
    return k;
}
