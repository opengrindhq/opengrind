function countPairs(nums, k) {
    const limit = 2000;
    const isPrime = new Array(limit + 1).fill(true);
    isPrime[0] = false;
    isPrime[1] = false;
    for (let p = 2; p * p <= limit; p++) {
        if (isPrime[p]) {
            for (let m = p * p; m <= limit; m += p) {
                isPrime[m] = false;
            }
        }
    }
    let count = 0;
    const n = nums.length;
    for (let i = 0; i < n; i++) {
        for (let j = i + 1; j < n; j++) {
            if ((nums[i] ^ nums[j]) < k && isPrime[nums[i] + nums[j]]) {
                count++;
            }
        }
    }
    return count;
}
