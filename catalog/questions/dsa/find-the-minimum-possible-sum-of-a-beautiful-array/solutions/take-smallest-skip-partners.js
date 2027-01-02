function minimumPossibleSum(n, target) {
    const MOD = 1000000007;
    const taken = new Set();
    let total = 0;
    let value = 1;
    while (taken.size < n) {
        const partner = target - value;
        if (!taken.has(partner)) {  // nothing kept so far makes the target with this value
            taken.add(value);
            total = (total + value) % MOD;  // reduced at each step, so it stays an exact number
        }
        value++;
    }
    return total;
}
