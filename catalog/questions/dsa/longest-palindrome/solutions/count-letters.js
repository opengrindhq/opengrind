/**
 * @param {string} s
 * @return {number}
 */
function longestPalindrome(s) {
    const counts = new Map();
    for (const ch of s) counts.set(ch, (counts.get(ch) || 0) + 1);
    let total = 0, hasOdd = false;
    for (const count of counts.values()) {
        total += count - (count % 2);
        if (count % 2 === 1) hasOdd = true;
    }
    return hasOdd ? total + 1 : total;
}
