/**
 * @param {string} s
 * @param {string} t
 * @return {number}
 */
function numDistinct(s, t) {
    // From letter i of s on, with j letters of t already picked: how many ways finish t?
    function count(i, j) {
        if (j === t.length) return 1;
        if (s.length - i < t.length - j) return 0;
        let choice = 'skip';
        const skip = count(i + 1, j);
        let use = 0;
        if (s[i] === t[j]) {
            choice = 'use';
            use = count(i + 1, j + 1);
        }
        const ways = skip + use;
        return ways;
    }

    return count(0, 0);
}
