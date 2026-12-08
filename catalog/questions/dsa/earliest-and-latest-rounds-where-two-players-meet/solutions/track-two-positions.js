/**
 * @param {number} n
 * @param {number} firstPlayer
 * @param {number} secondPlayer
 * @return {number[]}
 */
function earliestAndLatest(n, firstPlayer, secondPlayer) {
    const memo = new Map();

    // A surviving player counts before the first chosen player [1, 0], between them [0, 1], or after both [0, 0].
    const place = (p, l, r) => {
        if (p < l) return [1, 0];
        if (p > l && p < r) return [0, 1];
        return [0, 0];
    };

    // Rounds until the two chosen players meet, as [earliest, latest], from a row of m players. Positions are 1-based.
    const solve = (m, l, r) => {
        if (l + r === m + 1) return [1, 1];
        const key = m * 10000 + l * 100 + r;
        if (memo.has(key)) return memo.get(key);
        let outcomes = new Set(["0,0"]);
        for (let i = 1; i <= Math.floor(m / 2); i++) {
            const j = m + 1 - i;
            // A pair holding a chosen player: that player always goes on.
            if (i === l || i === r || j === l || j === r) continue;
            const next = new Set();
            for (const key2 of outcomes) {
                const [a, b] = key2.split(",").map(Number);
                for (const p of [i, j]) {
                    const [da, db] = place(p, l, r);
                    next.add((a + da) + "," + (b + db));
                }
            }
            outcomes = next;
        }
        if (m % 2 === 1) {
            const mid = (m + 1) / 2;
            if (mid !== l && mid !== r) {
                const [da, db] = place(mid, l, r);
                const next = new Set();
                for (const key2 of outcomes) {
                    const [a, b] = key2.split(",").map(Number);
                    next.add((a + da) + "," + (b + db));
                }
                outcomes = next;
            }
        }
        const nextRows = Math.floor((m + 1) / 2);
        let lo = Infinity, hi = 0;
        for (const key2 of outcomes) {
            const [a, b] = key2.split(",").map(Number);
            const [e, t] = solve(nextRows, a + 1, a + b + 2);
            lo = Math.min(lo, e);
            hi = Math.max(hi, t);
        }
        const result = [lo + 1, hi + 1];
        memo.set(key, result);
        return result;
    };

    return solve(n, firstPlayer, secondPlayer);
}
