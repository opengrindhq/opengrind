/**
 * @param {number[]} queries
 * @param {number} intLength
 * @return {number[]}
 */
function kthPalindrome(queries, intLength) {
    const halfLen = Math.floor((intLength + 1) / 2);
    const smallestHalf = 10 ** (halfLen - 1);
    const count = 9 * smallestHalf;  // one palindrome for each half from smallestHalf up
    return queries.map(k => {
        if (k > count) return -1;
        const s = String(smallestHalf + k - 1);
        const reversed = [...s].reverse().join('');
        // For an odd length, skip the middle digit (the last digit of s) when copying the half back.
        return Number(s + (intLength % 2 === 1 ? reversed.slice(1) : reversed));
    });
}
