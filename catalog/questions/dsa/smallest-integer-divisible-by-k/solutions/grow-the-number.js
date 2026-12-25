function smallestRepunitDivByK(k) {
    const divisor = BigInt(k);
    let n = 0n;
    for (let length = 1; length <= k; length++) {
        n = n * 10n + 1n;
        const rest = n % divisor;
        if (rest === 0n) return length;
    }
    return -1;
}
