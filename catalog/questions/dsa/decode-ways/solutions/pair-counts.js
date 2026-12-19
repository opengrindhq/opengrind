/**
 * @param {string} s
 * @return {number}
 */
function numDecodings(s) {
    let before = 1;                       // ways to cut no digits at all: one, cut nothing
    let ways = s[0] !== '0' ? 1 : 0;      // ways to cut the first digit
    for (let i = 1; i < s.length; i++) {
        let now = 0;
        if (s[i] !== '0') now += ways;    // the last piece is s[i] alone
        const pair = s.slice(i - 1, i + 1);
        if (Number(pair) >= 10 && Number(pair) <= 26) now += before;  // the last piece is the pair
        before = ways;
        ways = now;
    }
    return ways;
}
