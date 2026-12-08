function countClosedWalks(n) {
    const MOD = 1000000007;
    let atO = 1, atOther = 0;
    for (let i = 0; i < n; i++) {
        const nextO = (3 * atOther) % MOD;
        const nextOther = (atO + 2 * atOther) % MOD;
        atO = nextO;
        atOther = nextOther;
    }
    return atO;
}
