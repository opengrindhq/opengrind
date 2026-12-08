/**
 * @param {string} s
 * @return {boolean}
 */
function checkZeroOnes(s) {
    const longest = [0, 0];
    let run = 0;
    let prev = "";
    for (const ch of s) {
        run = ch === prev ? run + 1 : 1;
        prev = ch;
        const k = Number(ch);
        longest[k] = Math.max(longest[k], run);
    }
    return longest[1] > longest[0];
}
