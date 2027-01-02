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
    const good = new Array(1 << m).fill(false);
    good[0] = true;
    for (let mask = 1; mask < (1 << m); mask++) {
        if (mask & forced) continue;
        let first = -1, rest = mask;
        for (let v = 0; v < m; v++) {
            if (((mask >> v) & 1) && (into[v] & mask) === 0) {
                first = v;
                rest = mask ^ (1 << v);
                break;
            }
        }
        const fits = first !== -1 && good[rest];
        good[mask] = fits;
    }
    const bits = (x) => {
        let count = 0;
        for (; x; x &= x - 1) count++;
        return count;
    };
    let most = 0;
    for (let mask = 0; mask < (1 << m); mask++) {
        if (good[mask]) most = Math.max(most, bits(mask));
    }
    const out = [];
    for (let mask = 0; mask < (1 << m); mask++) {
        if (good[mask] && bits(mask) === most) {
            const vec = new Array(26).fill(0);
            for (let i = 0; i < m; i++) vec[letters[i]] = ((mask >> i) & 1) ? 1 : 2;
            out.push(vec);
        }
    }
    return out;
}
