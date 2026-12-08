/**
 * @param {string} s
 * @return {boolean}
 */
function checkValidString(s) {
    let low = 0, high = 0;
    for (const ch of s) {
        if (ch === '(') {
            low++;
            high++;
        } else if (ch === ')') {
            low--;
            high--;
        } else {
            low--;
            high++;
        }
        if (high < 0) {
            return false;
        }
        low = Math.max(low, 0);
    }
    return low === 0;
}
