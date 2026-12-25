function countEqualSubsequences(arr) {
    const MOD = 1000000007;
    let total = 0;
    for (let i = 0; i < arr.length; i++) {
        const x = arr[i];
        let seen = false;
        for (let j = 0; j < i; j++) {
            if (arr[j] === x) {
                seen = true;
                break;
            }
        }
        if (seen) continue;
        let c = 0;
        for (const y of arr) {
            if (y === x) c++;
        }
        let power = 1;
        for (let k = 0; k < c; k++) {
            power = (power * 2) % MOD;
        }
        const added = power - 1;
        total = (total + added) % MOD;
    }
    return total;
}
