function countTrapezoids(points) {
    const MOD = 1000000007n;
    const rows = new Map();
    for (const [, y] of points) {
        rows.set(y, (rows.get(y) || 0) + 1);
    }
    let total = 0n;
    let seen = 0n;
    for (const c of rows.values()) {
        const pairs = BigInt(c * (c - 1) / 2);
        total = (total + (pairs % MOD) * seen) % MOD;
        seen += pairs;
    }
    return Number(total);
}
