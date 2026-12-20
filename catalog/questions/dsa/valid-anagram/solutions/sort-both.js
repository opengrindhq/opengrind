/**
 * @param {string} s
 * @param {string} t
 * @return {boolean}
 */
function isAnagram(s, t) {
    if (s.length !== t.length) {
        return false; // different lengths can't hold the same letters
    }
    const sortedS = [...s].sort();
    const sortedT = [...t].sort();
    for (let i = 0; i < sortedS.length; i++) {
        if (sortedS[i] !== sortedT[i]) {
            return false;
        }
    }
    return true;
}
