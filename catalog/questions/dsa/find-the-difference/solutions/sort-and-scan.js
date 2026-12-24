/**
 * @param {string} s
 * @param {string} t
 * @return {character}
 */
function findTheDifference(s, t) {
    const sortedS = [...s].sort();
    const sortedT = [...t].sort();
    for (let i = 0; i < sortedS.length; i++) {
        if (sortedS[i] !== sortedT[i]) {
            return sortedT[i];
        }
    }
    // The sorted copies agree on every position of s, so the added letter sorts last.
    return sortedT[sortedT.length - 1];
}
