// Reads the digits from the back, so leading zeros never appear.
function reverse(x) {
    let reversed = 0;
    while (x > 0) {
        reversed = reversed * 10 + (x % 10);
        x = Math.floor(x / 10);
    }
    return reversed;
}

function countNicePairs(nums) {
    const MOD = 1000000007;
    let total = 0;
    const n = nums.length;
    for (let i = 0; i < n - 1; i++) {
        for (let j = i + 1; j < n; j++) {
            const left = nums[i] + reverse(nums[j]);
            const right = nums[j] + reverse(nums[i]);
            if (left === right) total++;
        }
    }
    return total % MOD;
}
