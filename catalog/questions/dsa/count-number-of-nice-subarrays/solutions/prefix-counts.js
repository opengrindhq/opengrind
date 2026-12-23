/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function numberOfSubarrays(nums, k) {
    const seen = new Array(nums.length + 1).fill(0); // seen[c]: how many times the running odd count has been c
    seen[0] = 1; // the count before the first number
    let odd = 0;
    let count = 0;
    for (const x of nums) {
        odd += x % 2;
        const need = odd - k; // the odd count just before a nice piece that ends here
        const found = need >= 0 ? seen[need] : 0;
        count += found;
        seen[odd]++;
    }
    return count;
}
