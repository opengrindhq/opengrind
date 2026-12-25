function checkRecord(n) {
    const MOD = 1000000007;
    // now[a][l]: good records so far with a absences (0 or 1) that end in exactly l late days (0, 1 or 2)
    let now = [[1, 0, 0], [0, 0, 0]];  // before day 1: one empty record
    for (let day = 1; day <= n; day++) {
        const before = now;
        now = [[0, 0, 0], [0, 0, 0]];
        for (let a = 0; a < 2; a++) {
            for (let l = 0; l < 3; l++) {
                const v = before[a][l];
                now[a][0] = (now[a][0] + v) % MOD;                     // P: ends the late run
                if (a === 0) now[1][0] = (now[1][0] + v) % MOD;        // A: ends the late run, uses up the one absence
                if (l < 2) now[a][l + 1] = (now[a][l + 1] + v) % MOD;  // L: makes the late run one longer
            }
        }
    }
    let total = 0;
    for (const row of now)
        for (const v of row) total = (total + v) % MOD;
    return total;
}
