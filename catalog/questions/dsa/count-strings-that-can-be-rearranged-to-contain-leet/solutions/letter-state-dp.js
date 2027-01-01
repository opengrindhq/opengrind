/**
 * @param {number} n
 * @return {number}
 */
function stringCount(n) {
    const MOD = 1000000007;
    // now[e][seen]: strings with e copies of e (2 means two or more).
    // seen is 0 for no l and no t, 1 for l, 2 for t, 3 for both.
    let now = [[0, 0, 0, 0], [0, 0, 0, 0], [0, 0, 0, 0]];
    now[0][0] = 1; // the empty string
    for (let letter = 1; letter <= n; letter++) {
        const before = now;
        now = [[0, 0, 0, 0], [0, 0, 0, 0], [0, 0, 0, 0]];
        for (let e = 0; e < 3; e++) {
            for (let seen = 0; seen < 4; seen++) {
                const ways = before[e][seen];
                now[e][seen] += 23 * ways;             // any letter but l, e and t
                now[e][seen | 1] += ways;              // an l
                now[e][seen | 2] += ways;              // a t
                now[Math.min(2, e + 1)][seen] += ways; // an e
            }
        }
        now = now.map((line) => line.map((ways) => ways % MOD));
    }
    return now[2][3];
}
