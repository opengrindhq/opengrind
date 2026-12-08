function countGoodStrings(low, high, zero, one) {
    const MOD = 1000000007;
    const ways = new Array(high + 1).fill(0);
    ways[0] = 1;
    for (let length = 1; length <= high; length++) {
        if (length >= zero) ways[length] += ways[length - zero];
        if (length >= one) ways[length] += ways[length - one];
        ways[length] %= MOD;
    }
    let total = 0;
    for (let length = low; length <= high; length++) {
        total = (total + ways[length]) % MOD;
    }
    return total;
}
