/**
 * @param {string} s
 * @return {number}
 */
function minimizedStringLength(s) {
    let i = 0;
    while (i < s.length) {
        const letter = s[i];
        // Look for the nearest copy of this letter to the left.
        let j = i - 1;
        while (j >= 0 && s[j] !== letter) {
            j--;
        }
        if (j >= 0) {
            s = s.slice(0, j) + s.slice(j + 1);  // delete it: position i now holds the next letter
        } else {
            i++;
        }
    }
    return s.length;
}
