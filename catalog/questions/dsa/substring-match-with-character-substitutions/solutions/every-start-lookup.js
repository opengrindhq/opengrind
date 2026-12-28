/**
 * @param {string} s
 * @param {string} sub
 * @param {string[][]} mappings
 * @return {boolean}
 */
function matchWithSubstitutions(s, sub, mappings) {
    const allowed = new Set();
    for (const [old, nw] of mappings) allowed.add(old + nw);
    const m = sub.length;
    for (let start = 0; start + m <= s.length; start++) {
        let fits = true;
        for (let k = 0; k < m && fits; k++) {
            const want = sub[k], got = s[start + k];
            fits = got === want || allowed.has(want + got);
        }
        if (fits) return true;
    }
    return false;
}
