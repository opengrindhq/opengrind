function countTrapezoids(points) {
    const MOD = 1000000007n;
    const rows = new Map(); // y-coordinate -> how many points share it
    for (const [, y] of points) {
        rows.set(y, (rows.get(y) || 0) + 1);
    }
    let total = 0n;
    let seen = 0n; // sides on the rows already passed
    for (const row of rows.keys()) {
        const count = rows.get(row);
        const sides = BigInt(count * (count - 1) / 2);
        const made = sides * seen;
        total = (total + made) % MOD;
        seen += sides;
    }
    return Number(total);
}
