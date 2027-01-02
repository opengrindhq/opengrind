function magicalProductSum(m, k, nums) {
    const MOD = 1000000007n;
    let result = 0n;

    const countOnes = (x) => {
        let ones = 0;
        while (x > 0) {
            ones += x % 2;
            x = Math.floor(x / 2); // the sum can pass 32 bits, so no bit operators
        }
        return ones;
    };

    const extend = (picked, powerSum, product) => {
        if (picked === m) {
            const ones = countOnes(powerSum);
            if (ones === k) result = (result + product) % MOD;
            return;
        }
        for (let position = 0; position < nums.length; position++)
            extend(picked + 1, powerSum + 2 ** position, product * BigInt(nums[position]) % MOD);
    };

    extend(0, 0, 1n);
    return Number(result);
}
