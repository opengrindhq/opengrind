/**
 * @param {number} n
 * @param {string} s1
 * @param {string} s2
 * @param {string} evil
 * @return {number}
 */
function findGoodStrings(n, s1, s2, evil) {
    const MOD = 1000000007;
    const m = evil.length;
    const fail = new Array(m).fill(0);
    let matched = 0;
    for (let i = 1; i < m; i++) {
        while (matched > 0 && evil[i] !== evil[matched]) matched = fail[matched - 1];
        if (evil[i] === evil[matched]) matched++;
        fail[i] = matched;
    }
    // step[st][c]: matched length after reading letter c from matched length st. m means evil appeared.
    const step = [];
    for (let st = 0; st < m; st++) {
        step.push(new Array(26).fill(0));
        for (let c = 0; c < 26; c++) {
            if (evil[st] === String.fromCharCode(97 + c)) {
                step[st][c] = st + 1;
            } else if (st > 0) {
                step[st][c] = step[fail[st - 1]][c];
            }
        }
    }
    // moves[st]: [next matched length, how many letters lead there], leaving out letters that finish evil.
    const moves = [];
    for (let st = 0; st < m; st++) {
        const cnt = new Array(m + 1).fill(0);
        for (let c = 0; c < 26; c++) cnt[step[st][c]]++;
        const list = [];
        for (let to = 0; to < m; to++) {
            if (cnt[to] > 0) list.push([to, cnt[to]]);
        }
        moves.push(list);
    }
    // Returns the good strings of length n at most bound, and whether bound itself is good.
    const countUpTo = (bound) => {
        let ways = new Array(m).fill(0);
        let tight = 0;
        let alive = true;
        for (let i = 0; i < n; i++) {
            const nxt = new Array(m).fill(0);
            for (let st = 0; st < m; st++) {
                if (ways[st] === 0) continue;
                for (const [to, mult] of moves[st]) {
                    nxt[to] = (nxt[to] + ways[st] * mult) % MOD;
                }
            }
            if (alive) {
                const limit = bound.charCodeAt(i) - 97;
                for (let c = 0; c < limit; c++) {
                    const to = step[tight][c];
                    if (to < m) nxt[to] = (nxt[to] + 1) % MOD;
                }
                tight = step[tight][limit];
                alive = tight < m;
            }
            ways = nxt;
        }
        let total = 0;
        for (const w of ways) total = (total + w) % MOD;
        if (alive) total = (total + 1) % MOD;
        return { total, alive };
    };
    const upper = countUpTo(s2);
    const lower = countUpTo(s1);
    let answer = (upper.total - lower.total + (lower.alive ? 1 : 0)) % MOD;
    if (answer < 0) answer += MOD;
    return answer;
}
