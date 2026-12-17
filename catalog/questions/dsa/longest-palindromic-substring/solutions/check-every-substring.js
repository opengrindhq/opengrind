function isPalindrome(piece) {
    let left = 0, right = piece.length - 1;
    while (left < right) {
        if (piece[left] !== piece[right]) return false;
        left++;
        right--;
    }
    return true;
}

/**
 * @param {string} s
 * @return {string}
 */
function longestPalindrome(s) {
    const n = s.length;
    let bestStart = 0, bestLength = 1;
    for (let start = 0; start < n; start++) {
        for (let end = start + 1; end <= n; end++) {
            const piece = s.slice(start, end);
            if (isPalindrome(piece) && piece.length > bestLength) {
                bestStart = start;
                bestLength = piece.length;
            }
        }
    }
    return s.slice(bestStart, bestStart + bestLength);
}
