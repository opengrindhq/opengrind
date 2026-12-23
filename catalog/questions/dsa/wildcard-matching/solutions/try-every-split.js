/**
 * @param {string} s
 * @param {string} p
 * @return {boolean}
 */
function isMatch(s, p) {
    const n = s.length, m = p.length;

    function matchFrom(i, j) {
        // Plain characters and question marks are matched one at a time; each star tries every place it could stop.
        while (j < m && p[j] !== '*') {
            if (i < n && (p[j] === '?' || p[j] === s[i])) {
                i++;
                j++;
            } else {
                return false;
            }
        }
        if (j === m) {
            return i === n;
        }
        for (let stop = i; stop <= n; stop++) {
            // The star takes the text from i up to, not including, stop.
            const matched = matchFrom(stop, j + 1);
            if (matched) {
                return true;
            }
        }
        return false;
    }

    return matchFrom(0, 0);
}
