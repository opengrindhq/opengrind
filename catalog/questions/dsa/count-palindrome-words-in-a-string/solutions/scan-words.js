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
        const end = i - 1;
        let left = start, right = end;
        let isPal = true;
        while (left < right) {
            const first = s[left].toLowerCase();
            const last = s[right].toLowerCase();
            if (first !== last) {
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
