function countTrapezoids(points) {
    const MOD = 1000000007n;
    const rows = new Map(); // y-coordinate -> how many points share it
    for (const [, y] of points) {
        rows.set(y, (rows.get(y) || 0) + 1);
    }
    const ys = [];
    const sides = []; // sides[i] is how many sides row ys[i] gives
    for (const row of rows.keys()) {
        const count = rows.get(row);
        ys.push(row);
        sides.push(BigInt(count * (count - 1) / 2));
    }
    let total = 0n;
    for (let i = 0; i + 1 < ys.length; i++) {
        for (let j = i + 1; j < ys.length; j++) {
            const made = sides[i] * sides[j];
            total = (total + made) % MOD;
        }
    }
    return Number(total);
}
