/**
 * @param {number} n
 * @param {string} s1
 * @param {string} s2
 * @param {string} evil
 * @return {number}
 */
function findGoodStrings(n, s1, s2, evil) {
    const MOD = 1000000007;
    let good = 0;
    let upcoming = s1;
    while (true) {
        const word = upcoming;
        const at = word.indexOf(evil); // where evil starts in word, or -1
        if (at < 0) good++;
        if (word >= s2) break;
        // The next string in order: raise the last letter that isn't z, and turn every z after it into a.
        let last = n - 1;
        while (word[last] === "z") last--;
        const raised = String.fromCharCode(word.charCodeAt(last) + 1);
        upcoming = word.slice(0, last) + raised + "a".repeat(n - 1 - last);
    }
    return good % MOD;
}
