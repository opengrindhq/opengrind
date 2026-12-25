function countGoodStrings(low, high, zero, one) {
    const MOD = 1000000007;
    const ways = new Array(high + 1).fill(0);
    ways[0] = 1; // the empty string
    for (let length = 1; length <= high; length++) {
        // Take off the last block. A block longer than the string adds nothing.
        const fromZero = length >= zero ? ways[length - zero] : 0;
        const fromOne = length >= one ? ways[length - one] : 0;
        const count = (fromZero + fromOne) % MOD;
        ways[length] = count;
    }
    let total = 0;
    for (let length = low; length <= high; length++) {
        total = (total + ways[length]) % MOD;
    }
    return total;
}
