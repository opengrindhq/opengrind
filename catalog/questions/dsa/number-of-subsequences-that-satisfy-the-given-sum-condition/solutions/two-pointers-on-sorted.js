/**
 * @param {number[]} nums
 * @param {number} target
 * @return {number}
 */
function numSubseq(nums, target) {
    const MOD = 1000000007;
    const a = nums.slice().sort((x, y) => x - y);
    const n = a.length;
    const power = new Array(n).fill(1);
    for (let i = 1; i < n; i++) {
        power[i] = (power[i - 1] * 2) % MOD;
    }
    let count = 0;
    let left = 0, right = n - 1;
    while (left <= right) {
        const smallest = a[left];
        const largest = a[right];
        const ends = smallest + largest;
        if (ends <= target) {
            const span = right - left;
            const added = power[span];
            count = (count + added) % MOD;
            left++;
        } else {
            right--;
        }
    }
    return count;
}
