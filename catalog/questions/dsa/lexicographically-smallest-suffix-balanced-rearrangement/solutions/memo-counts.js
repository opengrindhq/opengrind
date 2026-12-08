/**
 * @param {string} s
 * @param {number} k
 * @return {string}
 */
function balancedRearrangement(s, k) {
    const letters = [...new Set(s)].sort();
    const start = letters.map(c => s.split(c).length - 1);
    const memo = new Map();

    function feasible(state) {
        const key = state.join(",");
        if (memo.has(key)) return memo.get(key);
        const hi = Math.max(...state);
        const lo = Math.min(...state);
        let ok = false;
        if (hi - lo > k) {
            ok = false;
        } else if (hi === 0) {
            ok = true;
        } else {
            for (let i = 0; i < state.length && !ok; i++) {
                if (state[i] > 0) {
                    const next = state.slice();
                    next[i]--;
                    ok = feasible(next);
                }
            }
        }
        memo.set(key, ok);
        return ok;
    }

    if (!feasible(start)) return "-1";
    const out = [];
    let state = start.slice();
    for (let step = 0; step < s.length; step++) {
        for (let i = 0; i < letters.length; i++) {
            if (state[i] > 0) {
                const next = state.slice();
                next[i]--;
                if (feasible(next)) {
                    out.push(letters[i]);
                    state = next;
                    break;
                }
            }
        }
    }
    return out.join("");
}
