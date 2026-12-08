/**
 * @param {string} s
 * @return {number}
 */
function countPalindromeWords(s) {
    let count = 0;
    let i = 0;
    const n = s.length;
    while (i < n) {
        if (/\s/.test(s[i])) {
            i++;
            continue;
        }
        const start = i;
        while (i < n && !/\s/.test(s[i])) {
            i++;
        }
        let left = start, right = i - 1;
        let isPal = true;
        while (left < right) {
            if (s[left].toLowerCase() !== s[right].toLowerCase()) {
                isPal = false;
                break;
            }
            left++;
            right--;
        }
        if (isPal) count++;
    }
    return count;
}
