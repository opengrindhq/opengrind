/**
 * @param {string} s
 * @return {string[]}
 */
function letterCasePermutation(s) {
    let results = [""];
    for (const ch of s) {
        const next = [];
        for (const r of results) {
            if (/[a-zA-Z]/.test(ch)) {
                next.push(r + ch.toLowerCase(), r + ch.toUpperCase());
            } else {
                next.push(r + ch);
            }
        }
        results = next;
    }
    return results;
}
