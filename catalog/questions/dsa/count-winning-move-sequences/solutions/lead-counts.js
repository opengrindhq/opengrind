/**
 * @param {string} s
 * @return {number}
 */
function countWinningSequences(s) {
    const MOD = 1000000007;
    const n = s.length, width = 2 * n + 1, mid = n;
    const code = (c) => (c === 'F' ? 0 : (c === 'W' ? 1 : 2));
    const gain = (b, a) => {
        const d = ((b - a) % 3 + 3) % 3;
        return d === 1 ? 1 : (d === 2 ? -1 : 0);
    };
    let dp = [0, 1, 2].map(() => new Array(width).fill(0));
    for (let b = 0; b < 3; b++) dp[b][mid + gain(b, code(s[0]))] = 1;
    for (let i = 1; i < n; i++) {
        const a = code(s[i]);
        const total = new Array(width);
        for (let j = 0; j < width; j++) total[j] = (dp[0][j] + dp[1][j] + dp[2][j]) % MOD;
        const nxt = [0, 1, 2].map(() => new Array(width).fill(0));
        for (let b = 0; b < 3; b++) {
            const g = gain(b, a);
            for (let j = 0; j < width; j++) {
                const t = j + g;
                if (t >= 0 && t < width) nxt[b][t] = (total[j] - dp[b][j] + MOD) % MOD;
            }
        }
        dp = nxt;
    }
    let ans = 0;
    for (let b = 0; b < 3; b++) for (let j = mid + 1; j < width; j++) ans = (ans + dp[b][j]) % MOD;
    return ans;
}
