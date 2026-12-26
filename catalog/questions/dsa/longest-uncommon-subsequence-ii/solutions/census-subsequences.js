/**
 * @param {string[]} strs
 * @return {number}
 */
function findLongestUncommon(strs) {
    // Count, for every distinct string, how many entries can make it.
    const owners = new Map();
    for (const s of strs) {
        const found = new Set();
        for (let mask = 0; mask < 1 << s.length; mask++) {
            let t = "";
            for (let i = 0; i < s.length; i++) {
                if ((mask >> i) & 1) {
                    t += s[i];
                }
            }
            found.add(t);
        }
        for (const t of found) {
            owners.set(t, (owners.get(t) ?? 0) + 1);
        }
    }
    let best = -1;
    for (const [t, count] of owners) {
        if (count === 1) {
            best = Math.max(best, t.length);
        }
    }
    return best;
}
