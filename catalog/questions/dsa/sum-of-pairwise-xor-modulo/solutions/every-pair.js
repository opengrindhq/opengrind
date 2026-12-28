function sumPairwiseXorModulo(arr1, arr2) {
    const MOD = 1000000007;
    let total = 0;
    for (const x of arr1) {
        for (const y of arr2) {
            const xored = x ^ y; // a 1 in every place where the two numbers differ
            // The full sum can pass the largest exact Number, so keep only the remainder.
            total = (total + xored) % MOD;
        }
    }
    return total;
}
