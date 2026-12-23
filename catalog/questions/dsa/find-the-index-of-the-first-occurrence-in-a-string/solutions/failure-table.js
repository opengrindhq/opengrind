/**
 * @param {string} haystack
 * @param {string} needle
 * @return {number}
 */
function strStr(haystack, needle) {
    const m = needle.length;
    const fail = new Array(m).fill(0);
    let k = 0;
    for (let i = 1; i < m; i++) {
        while (k > 0 && needle[i] !== needle[k]) {
            k = fail[k - 1];
        }
        if (needle[i] === needle[k]) {
            k++;
        }
        fail[i] = k;
    }
    k = 0;
    for (let i = 0; i < haystack.length; i++) {
        const letter = haystack[i];
        while (k > 0 && letter !== needle[k]) {
            k = fail[k - 1];
        }
        if (letter === needle[k]) {
            k++;
        }
        // The earliest start not ruled out yet.
        const start = i - k + 1;
        if (k === m) {
            return start;
        }
    }
    return -1;
}
