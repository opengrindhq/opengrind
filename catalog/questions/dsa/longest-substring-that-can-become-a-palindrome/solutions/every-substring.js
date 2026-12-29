/**
 * @param {string} s
 * @return {number}
 */
function longestPalindromeLength(s) {
    let best = 0;
    const n = s.length;
    for (let start = 0; start < n; start++) {
        const parity = new Array(10).fill(0); // 1 for each digit whose count in the substring is odd
        let odd = 0; // how many digits have an odd count
        for (let end = start; end < n; end++) {
            const d = s.charCodeAt(end) - 48;
            parity[d] ^= 1;
            odd += parity[d] ? 1 : -1;
            const length = end - start + 1;
            if (odd <= 1) best = Math.max(best, length);
        }
    }
    return best;
}
