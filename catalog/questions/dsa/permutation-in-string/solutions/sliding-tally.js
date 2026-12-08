/**
 * @param {string} s1
 * @param {string} s2
 * @return {boolean}
 */
function checkInclusion(s1, s2) {
    const size = s1.length, n = s2.length;
    if (size > n) return false;
    const need = new Array(26).fill(0);
    const have = new Array(26).fill(0);
    for (let i = 0; i < size; i++) need[s1.charCodeAt(i) - 97]++;
    for (let i = 0; i < n; i++) {
        have[s2.charCodeAt(i) - 97]++;
        if (i >= size) have[s2.charCodeAt(i - size) - 97]--;
        if (i >= size - 1 && have.every((count, letter) => count === need[letter])) return true;
    }
    return false;
}
