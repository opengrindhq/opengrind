/**
 * @param {string} s
 * @return {number}
 */
function longestPalindrome(s) {
    const counts = new Map();
    for (const ch of s) counts.set(ch, (counts.get(ch) || 0) + 1);
    let total = 0, hasOdd = false;
    for (const [letter, count] of counts) {
        const spare = count % 2;  // 1 when one copy is left without a partner
        const used = count - spare;
        total += used;
        if (spare === 1) hasOdd = true;
    }
    return hasOdd ? total + 1 : total;
}
