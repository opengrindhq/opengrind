/**
 * @param {string} haystack
 * @param {string} needle
 * @return {number}
 */
function strStr(haystack, needle) {
    const n = haystack.length, m = needle.length;
    for (let start = 0; start < n - m + 1; start++) {
        let k = 0;
        while (k < m && haystack[start + k] === needle[k]) {
            k++;
        }
        if (k === m) {
            return start;
        }
    }
    return -1;
}
