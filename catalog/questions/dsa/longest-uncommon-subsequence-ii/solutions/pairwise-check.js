/**
 * @param {string[]} strs
 * @return {number}
 */
function findLongestUncommon(strs) {
    const isSubsequence = (s, t) => {
        let i = 0;
        for (let j = 0; j < t.length && i < s.length; j++) {
            if (s[i] === t[j]) {
                i++;
            }
        }
        return i === s.length;
    };
    let best = -1;
    for (let i = 0; i < strs.length; i++) {
        let uncommon = true;
        // An equal entry at another position can make strs[i], so it rules it out.
        for (let j = 0; j < strs.length && uncommon; j++) {
            if (i !== j && isSubsequence(strs[i], strs[j])) {
                uncommon = false;
            }
        }
        if (uncommon) {
            best = Math.max(best, strs[i].length);
        }
    }
    return best;
}
