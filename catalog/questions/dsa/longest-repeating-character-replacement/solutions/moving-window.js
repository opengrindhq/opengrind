/**
 * @param {string} s
 * @param {number} k
 * @return {number}
 */
function characterReplacement(s, k) {
    const count = new Array(26).fill(0);
    let left = 0;
    let top = 0;  // the best letter count seen in any window so far
    for (let right = 0; right < s.length; right++) {
        const c = s.charCodeAt(right) - 65;
        count[c]++;
        top = Math.max(top, count[c]);
        if (right - left + 1 - top > k) {
            count[s.charCodeAt(left) - 65]--;
            left++;
        }
    }
    return s.length - left;
}
