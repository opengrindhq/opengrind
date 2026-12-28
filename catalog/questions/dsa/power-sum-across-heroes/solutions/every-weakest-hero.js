const MOD = 1000000007n;

function sumOfPower(nums) {
    const values = [...nums].sort((a, b) => a - b).map(BigInt);
    let total = 0n;
    for (let i = 0; i < values.length; i++) {
        const top = values[i];
        const square = top * top % MOD;
        let added = square * top % MOD;  // the group of this hero alone
        total = (total + added) % MOD;
        for (let j = 0; j < i; j++) {
            const weakest = values[j];
            const between = i - j - 1;
            const ways = powerOfTwo(between);  // each hero between them is in or out
            added = square * weakest % MOD * ways % MOD;
            total = (total + added) % MOD;
        }
    }
    return Number(total);
}

function powerOfTwo(exponent) {
    let result = 1n;
    let base = 2n;
    for (; exponent > 0; exponent = Math.floor(exponent / 2)) {
        if (exponent % 2 === 1) result = result * base % MOD;
        base = base * base % MOD;
    }
    return result;
}
