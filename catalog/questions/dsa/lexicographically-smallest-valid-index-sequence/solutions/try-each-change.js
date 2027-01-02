/**
 * @param {string} word1
 * @param {string} word2
 * @return {number[]}
 */
function smallestValidIndices(word1, word2) {
    const n = word1.length, m = word2.length;
    const smaller = (a, b) => {
        for (let k = 0; k < a.length; k++) {
            if (a[k] !== b[k]) return a[k] < b[k];
        }
        return false;
    };
    let best = [];
    for (let free = 0; free < m; free++) {
        // word2[free] may take any letter; every other letter must match exactly.
        const picks = [];
        for (let i = 0; i < n; i++) {
            const j = picks.length;
            if (j < m && (j === free || word1[i] === word2[j])) picks.push(i);
        }
        if (picks.length === m && (best.length === 0 || smaller(picks, best))) best = picks;
    }
    return best;
}
