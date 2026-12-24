/**
 * @param {string} s
 * @return {number}
 */
function lengthOfLastWord(s) {
    let end = s.length - 1;
    while (s[end] === " ") end--;
    let start = end;
    while (start >= 0 && s[start] !== " ") start--;
    const length = end - start; // start is one place before the word, so nothing to add
    return length;
}
