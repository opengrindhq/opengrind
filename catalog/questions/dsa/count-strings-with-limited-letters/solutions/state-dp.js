/**
 * @param {number} n
 * @return {number}
 */
function countStrings(n) {
    const MOD = 1000000007;
    // now[b][c] counts the valid strings so far with b b's and c c's.
    let now = [[0, 0, 0], [0, 0, 0]];
    now[0][0] = 1;  // before the first letter: only the empty string
    for (let letter = 1; letter <= n; letter++) {
        const before = now;
        now = [[0, 0, 0], [0, 0, 0]];
        for (let b = 0; b < 2; b++) {
            for (let c = 0; c < 3; c++) {
                const v = before[b][c];
                if (v === 0) continue;
                now[b][c] = (now[b][c] + v) % MOD;                     // add an a
                if (b < 1) now[b + 1][c] = (now[b + 1][c] + v) % MOD;  // add a b
                if (c < 2) now[b][c + 1] = (now[b][c + 1] + v) % MOD;  // add a c
            }
        }
    }
    let total = 0;
    for (let b = 0; b < 2; b++)
        for (let c = 0; c < 3; c++) total = (total + now[b][c]) % MOD;
    return total;
}
