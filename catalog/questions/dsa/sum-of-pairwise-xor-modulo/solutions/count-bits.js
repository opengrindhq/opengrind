function sumPairwiseXorModulo(arr1, arr2) {
    const MOD = 1000000007n;
    const n = arr1.length;
    let total = 0n;
    for (let b = 0; b < 31; b++) {
        let ones1 = 0, ones2 = 0;
        for (const x of arr1) ones1 += (x >> b) & 1;
        for (const y of arr2) ones2 += (y >> b) & 1;
        const differing = BigInt(ones1 * (n - ones2) + (n - ones1) * ones2);
        total = (total + differing * (1n << BigInt(b))) % MOD;
    }
    return Number(total);
}
