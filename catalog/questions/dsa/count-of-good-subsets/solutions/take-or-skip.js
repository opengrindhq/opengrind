function countGoodSubsets(nums) {
    const MOD = 1000000007;
    const primes = [2, 3, 5, 7, 11, 13, 17, 19, 23, 29];

    function repeatsPrime(product) {
        return primes.some((p) => product % (p * p) === 0);
    }

    function choose(i, product) {
        if (repeatsPrime(product)) return 0;
        if (i === nums.length) return product > 1 ? 1 : 0;
        const value = nums[i];
        let total = 0;
        // Taking the value multiplies the product by it. Skipping it multiplies by 1.
        for (const factor of [value, 1]) {
            total += choose(i + 1, product * factor);
        }
        const count = total % MOD;
        return count;
    }

    return choose(0, 1);
}
