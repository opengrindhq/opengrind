function countHousePlacements(n) {
    const MOD = 1000000007;
    let prev = 1, cur = 2;
    for (let i = 1; i < n; i++) {
        [prev, cur] = [cur, (prev + cur) % MOD];
    }
    return Number(BigInt(cur) * BigInt(cur) % BigInt(MOD));
}
