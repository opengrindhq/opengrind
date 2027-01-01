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
    for (let end = 1; end < m; end++) {
        while (matched > 0 && evil[end] !== evil[matched]) matched = fail[matched - 1];
        if (evil[end] === evil[matched]) matched++;
        fail[end] = matched;
    }
    // step[st][c]: matched length after reading letter c from matched length st. m means evil appeared.
    const step = [];
    for (let st = 0; st < m; st++) {
        const back = st > 0 ? fail[st - 1] : 0; // the shorter match left when the next letter doesn't continue
        const row = st > 0 ? step[back].slice() : new Array(26).fill(0);
        row[evil.charCodeAt(st) - 97] = st + 1;
        step.push(row);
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
            const letter = bound[i];
            const before = ways;
            const carried = new Array(m).fill(0); // strings that were already below, one letter longer
            for (let st = 0; st < m; st++) {
                if (before[st] === 0) continue;
                for (const [to, mult] of moves[st]) {
                    carried[to] = (carried[to] + before[st] * mult) % MOD;
                }
            }
            const joined = new Array(m).fill(0); // strings that go below the bound at this letter
            if (alive) {
                const limit = letter.charCodeAt(0) - 97; // how many letters are smaller
                for (let c = 0; c < limit; c++) {
                    const to = step[tight][c];
                    if (to < m) joined[to]++;
                }
                tight = step[tight][limit];
                alive = tight < m;
            }
            const after = carried.map((count, st) => (count + joined[st]) % MOD);
            ways = after;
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
