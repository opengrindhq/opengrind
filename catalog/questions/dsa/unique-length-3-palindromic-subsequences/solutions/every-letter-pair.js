/**
 * @param {string} s
 * @return {number}
 */
function countPalindromicSubsequence(s) {
    const letters = "abcdefghijklmnopqrstuvwxyz";
    let total = 0;
    for (const end of letters) {
        for (const middle of letters) {
            const target = end + middle + end;
            // Read the word once, matching the target letters in order.
            let matched = 0;
            for (let i = 0; i < s.length; i++) {
                if (s[i] === target[matched]) {
                    matched++;
                    if (matched === 3) break;
                }
            }
            if (matched === 3) total++;
        }
    }
    return total;
}
