/**
 * @param {number[]} queries
 * @param {number} intLength
 * @return {number[]}
 */
function kthPalindrome(queries, intLength) {
    const halfLen = Math.floor((intLength + 1) / 2);
    const smallestHalf = 10 ** (halfLen - 1);
    const answer = [];
    for (const k of queries) {
        let found = -1;
        let seen = 0;
        // Walk every palindrome of this length from the smallest, and stop at the k-th.
        for (let half = smallestHalf; half < 10 * smallestHalf; half++) {
            const front = String(half);
            let back = [...front].reverse().join('');
            // An odd length has one middle digit, and front already holds it.
            if (intLength % 2 === 1) back = back.slice(1);
            const palindrome = front + back;
            seen++;
            if (seen === k) {
                found = Number(palindrome);
                break;
            }
        }
        answer.push(found);
    }
    return answer;
}
