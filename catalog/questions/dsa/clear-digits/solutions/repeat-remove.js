/**
 * @param {string} s
 * @return {string}
 */
function clearDigits(s) {
    const isDigit = (ch) => ch >= '0' && ch <= '9';
    const chars = s.split('');
    while (true) {
        let d = chars.findIndex(isDigit);
        if (d === -1) {
            return chars.join('');
        }
        let j = d - 1;
        while (j >= 0 && isDigit(chars[j])) {
            j--;
        }
        if (j >= 0) {
            chars.splice(j, 1);
            d--;
        }
        chars.splice(d, 1);
    }
}
