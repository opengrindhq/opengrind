/**
 * @param {number[]} nums
 * @return {number}
 */
function maximumLength(nums) {
    const n = nums.length;
    const parity = nums.map((x) => x % 2);
    // The longest good list ending at nums[i], with every pair sum even and with every pair sum odd.
    // A number alone is a list of 1.
    const even = new Array(n).fill(1);
    const odd = new Array(n).fill(1);
    let best = 0;
    for (let i = 0; i < n; i++) {
        for (let j = 0; j < i; j++) {
            if (parity[j] === parity[i]) {
                even[i] = Math.max(even[i], even[j] + 1);
            } else {
                odd[i] = Math.max(odd[i], odd[j] + 1);
            }
        }
        best = Math.max(best, even[i], odd[i]);
    }
    return best;
}
