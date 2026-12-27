/**
 * @param {string} left
 * @param {string} right
 * @return {number}
 */
function superpalindromesInRange(left, right) {
    // Squares reach 10^18, past what a plain number holds exactly, so the numbers are BigInts.
    const low = BigInt(left), high = BigInt(right);
    let count = 0;
    let root = 1n;
    while (root * root <= high) {
        const square = root * root;
        const rootSame = isPalindrome(root.toString());
        const squareSame = isPalindrome(square.toString());
        if (square >= low && rootSame && squareSame) count++;
        root++;
    }
    return count;
}

function isPalindrome(s) {
    return s === [...s].reverse().join('');
}
