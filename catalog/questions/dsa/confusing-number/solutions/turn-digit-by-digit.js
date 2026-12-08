/**
 * @param {number} n
 * @return {boolean}
 */
function confusingNumber(n) {
    // Turned value of each digit, or -1 when the digit can't be turned.
    const flipped = [0, 1, -1, -1, -1, -1, 9, -1, 8, 6];
    let turned = 0, rest = n;
    while (rest > 0) {
        const digit = rest % 10;
        if (flipped[digit] < 0) return false;
        // The last digit of n becomes the first digit of the turned number.
        turned = turned * 10 + flipped[digit];
        rest = Math.floor(rest / 10);
    }
    return turned !== n;
}
