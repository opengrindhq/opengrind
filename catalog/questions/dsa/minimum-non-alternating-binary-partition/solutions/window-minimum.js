/**
 * @param {string} s
 * @param {number} frame
 * @return {number}
 */
function minPieces(s, frame) {
    const n = s.length;
    const INF = 1000000000;
    const dp = new Array(n + 1).fill(INF);
    dp[0] = 0;
    const q = [];
    let head = 0;
    let pushed = -1, lastPair = -1;
    for (let i = 1; i <= n; i++) {
        if (i >= 2 && s[i - 2] === s[i - 1]) lastPair = i - 2;
        while (pushed < lastPair) {
            pushed++;
            while (q.length > head && dp[q[q.length - 1]] >= dp[pushed]) q.pop();
            q.push(pushed);
        }
        const low = Math.max(0, i - frame);
        while (head < q.length && q[head] < low) head++;
        if (head < q.length) dp[i] = dp[q[head]] + 1;
    }
    return dp[n] >= INF ? -1 : dp[n];
}
