/**
 * @param {string} s
 * @return {number}
 */
function longestPalindrome(s) {
    const letters = [...s].sort();
    let total = 0, hasOdd = false;
    let i = 0;
    while (i < letters.length) {
        const letter = letters[i];
        let j = i;
        while (j < letters.length && letters[j] === letter) j++;
        const count = j - i;
        const spare = count % 2;  // 1 when one copy is left without a partner
        const used = count - spare;
        total += used;
        if (spare === 1) hasOdd = true;
        i = j;
    }
    return hasOdd ? total + 1 : total;
}
