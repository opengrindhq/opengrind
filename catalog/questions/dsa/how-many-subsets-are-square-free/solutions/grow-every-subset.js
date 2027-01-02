const PRIMES = [2, 3, 5, 7, 11, 13, 17, 19, 23, 29];
const MOD = 1000000007;

// A prime that is in the product twice, or 0 when there is none.
function repeatedPrime(product) {
    for (const p of PRIMES) {
        if (product % (p * p) === 0) {
            return p;
        }
    }
    return 0;
}

// Counts this subset and every square-free one made by adding later positions to it.
function extend(nums, start, product) {
    let total = 1;
    for (let i = start; i < nums.length; i++) {
        const value = nums[i];
        const grown = product * value;
        const repeated = repeatedPrime(grown);
        const squareFree = repeated === 0;
        if (squareFree) {
            total += extend(nums, i + 1, grown);
        }
    }
    return total % MOD;
}

function squareFreeSubsets(nums) {
    return (extend(nums, 0, 1) - 1 + MOD) % MOD;
}
