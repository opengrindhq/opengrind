/**
 * @param {string[]} words
 * @return {number[][]}
 */
function shortestSupersequenceCounts(words) {
    const present = new Array(26).fill(false);
    for (const w of words) {
        for (const c of w) present[c.charCodeAt(0) - 97] = true;
    }
    const index = new Array(26).fill(-1);
    const letters = [];
    for (let c = 0; c < 26; c++) {
        if (present[c]) {
            index[c] = letters.length;
            letters.push(c);
        }
    }
    const m = letters.length;
    const into = new Array(m).fill(0);
    let forced = 0;
    for (const w of words) {
        const a = index[w.charCodeAt(0) - 97], b = index[w.charCodeAt(1) - 97];
        if (a === b) forced |= 1 << a;
        else into[b] |= 1 << a;
    }
    const bits = (x) => {
        let count = 0;
        for (; x; x &= x - 1) count++;
        return count;
    };
    const out = [];
    // size: how many letters appear once. Start with as many as possible, so few are doubled.
    for (let size = m; size >= 0 && out.length === 0; size--) {
        for (let once = 0; once < (1 << m); once++) {
            if ((once & forced) !== 0 || bits(once) !== size) continue;
            // Place the letters of once in order: each must have no arrow from one still left.
            let left = once;
            while (left !== 0) {
                let first = -1;
                for (let v = 0; v < m; v++) {
                    if (((left >> v) & 1) !== 0 && (into[v] & left) === 0) {
                        first = v;
                        break;
                    }
                }
                if (first === -1) break;
                left ^= 1 << first;
            }
            if (left === 0) {
                const vec = new Array(26).fill(0);
                for (let i = 0; i < m; i++) vec[letters[i]] = ((once >> i) & 1) !== 0 ? 1 : 2;
                out.push(vec);
            }
        }
    }
    return out;
}
