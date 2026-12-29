/**
 * @param {string} s
 * @return {boolean}
 */
function checkZeroOnes(s) {
    const longest = [0, 0];
    let run = 0;
    let prev = "";
    for (let i = 0; i < s.length; i++) {
        const ch = s[i];
        // A match grows the block; a different character is the first of a new one.
        run = ch === prev ? run + 1 : 1;
        prev = ch;
        const k = Number(ch);
        longest[k] = Math.max(longest[k], run);
    }
    return longest[1] > longest[0];
}
