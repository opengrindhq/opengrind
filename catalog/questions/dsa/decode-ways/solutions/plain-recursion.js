/**
 * @param {string} s
 * @return {number}
 */
function numDecodings(s) {
    const n = s.length;
    // The ways to cut the digits from position i to the end.
    function countFrom(i) {
        if (i === n) {
            return 1;  // nothing is left: the cut is finished, which is one way
        }
        if (s[i] === '0') {
            return 0;  // no piece starts with 0
        }
        let piece = s[i];  // the first piece: one digit
        const alone = countFrom(i + 1);  // the ways if the first piece is one digit
        let total = alone;
        if (i + 1 < n && Number(s.slice(i, i + 2)) >= 10 && Number(s.slice(i, i + 2)) <= 26) {
            piece = s.slice(i, i + 2);  // or two digits, a code from 10 to 26
            const paired = countFrom(i + 2);  // the ways if it is the pair
            total += paired;
        }
        return total;
    }
    return countFrom(0);
}
