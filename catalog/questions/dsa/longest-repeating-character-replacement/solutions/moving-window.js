/**
 * @param {string} s
 * @param {number} k
 * @return {number}
 */
function characterReplacement(s, k) {
    const count = new Array(26).fill(0);
    let left = 0;
    let top = 0;  // the most times one letter has filled the window so far
    for (let right = 0; right < s.length; right++) {
        const c = s.charCodeAt(right) - 65;
        count[c]++;
        top = Math.max(top, count[c]);
        const size = right - left + 1;  // the window with the new letter in it
        const changes = size - top;  // letters to change so the window is one letter
        if (changes > k) {
            count[s.charCodeAt(left) - 65]--;
            left++;
        }
        const length = right - left + 1;  // the window kept: the longest fit found so far
    }
    return s.length - left;
}
