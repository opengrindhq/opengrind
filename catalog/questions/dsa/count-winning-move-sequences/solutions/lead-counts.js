/**
 * @param {string} s
 * @return {number}
 */
function countWinningSequences(s) {
    const MOD = 1000000007;
    const code = { F: 0, W: 1, E: 2 };  // each move beats the one before it, going round
    const n = s.length, width = 2 * n + 1, mid = n;  // column mid + d holds lead d
    const gain = (bob, alice) => {
        const d = (bob - alice + 3) % 3;
        return d === 1 ? 1 : (d === 2 ? -1 : 0);
    };
    // now[b][mid + d]: Bob's plays so far that end in move b with lead d
    let now = [0, 1, 2].map(() => new Array(width).fill(0));
    for (let b = 0; b < 3; b++) now[b][mid + gain(b, code[s[0]])] = 1;
    for (let r = 1; r < n; r++) {
        const alice = code[s[r]];
        const before = now;
        now = [0, 1, 2].map(() => new Array(width).fill(0));
        for (let b = 0; b < 3; b++) {
            // Bob's move before this one was either of the other two, never b.
            const one = (b + 1) % 3, two = (b + 2) % 3;
            const g = gain(b, alice);
            for (let j = 0; j < width; j++) {
                const t = j + g;
                if (t >= 0 && t < width) now[b][t] = (before[one][j] + before[two][j]) % MOD;
            }
        }
    }
    let wins = 0;
    for (let b = 0; b < 3; b++) for (let j = mid + 1; j < width; j++) wins = (wins + now[b][j]) % MOD;
    return wins;
}
