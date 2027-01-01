function countBinaryStrings(n) {
    const MOD = 1000000007;
    // Counts for length 1: the strings 0 and 1.
    let endingZero = 1, endingOne = 1;
    for (let length = 2; length <= n; length++) {
        const newZero = (endingZero + endingOne) % MOD;
        const newOne = endingZero;
        endingZero = newZero;
        endingOne = newOne;
    }
    const total = (endingZero + endingOne) % MOD;
    return total;
}
