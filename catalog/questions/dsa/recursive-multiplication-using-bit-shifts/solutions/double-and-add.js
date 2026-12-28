function multiplyMod(m, n) {
    const MOD = 1000000007;

    // What `count` copies of `copy` add up to.
    function addUp(copy, count) {
        if (count === 0) return 0;
        const spare = (count & 1) ? copy : 0; // an odd count leaves one copy with no partner
        // copy is at most 1000000006, so its double still fits the 32 bits a shift works on.
        const doubled = (copy << 1) % MOD; // what every pair is worth
        const pairs = count >> 1;
        const rest = addUp(doubled, pairs);
        const total = (rest + spare) % MOD;
        return total;
    }

    return addUp(m % MOD, n);
}
