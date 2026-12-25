function countGoodStrings(low, high, zero, one) {
    const MOD = 1000000007;

    function ways(length) {
        if (length === 0) {
            const built = 1; // nothing left to fill: one whole string
            return built;
        }
        let count = 0;
        for (const block of [zero, one]) { // the last block
            if (length >= block) {
                const rest = length - block;
                count = (count + ways(rest)) % MOD;
            }
        }
        return count;
    }

    let total = 0;
    for (let target = low; target <= high; target++) {
        total += ways(target);
    }
    const result = total % MOD;
    return result;
}
