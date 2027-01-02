function mirror(half, intLength) {
    const front = String(half);
    let back = [...front].reverse().join('');
    // An odd length has one middle digit, and front already holds it.
    if (intLength % 2 === 1) back = back.slice(1);
    const whole = front + back;
    return Number(whole);
}

/**
 * @param {number[]} queries
 * @param {number} intLength
 * @return {number[]}
 */
function kthPalindrome(queries, intLength) {
    const halfLen = Math.floor((intLength + 1) / 2);
    const smallestHalf = 10 ** (halfLen - 1);
    const count = 9 * smallestHalf;  // one palindrome for each half from smallestHalf up
    const answer = [];
    for (const k of queries) {
        if (k > count) {
            answer.push(-1);
        } else {
            const half = smallestHalf + k - 1;
            const palindrome = mirror(half, intLength);
            answer.push(palindrome);
        }
    }
    return answer;
}
