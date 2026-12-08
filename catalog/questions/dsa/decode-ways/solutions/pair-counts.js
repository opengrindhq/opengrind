/**
 * @param {string} s
 * @return {number}
 */
function numDecodings(s) {
    let before = 1;
    let ways = s[0] !== '0' ? 1 : 0;
    for (let i = 1; i < s.length; i++) {
        let now = 0;
        if (s[i] !== '0') now += ways;
        const two = Number(s.slice(i - 1, i + 1));
        if (two >= 10 && two <= 26) now += before;
        before = ways;
        ways = now;
    }
    return ways;
}
