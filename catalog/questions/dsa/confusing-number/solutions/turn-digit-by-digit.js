/**
 * @param {number} n
 * @return {boolean}
 */
function confusingNumber(n) {
    // What each digit reads as after the turn, or -1 when it can't be turned.
    const turn = [0, 1, -1, -1, -1, -1, 9, -1, 8, 6];
    let turned = 0, rest = n;
    while (rest > 0) {
        const digit = rest % 10;
        const reads = turn[digit];
        if (reads < 0) return false;
        // Times ten moves the digits already there one place left, so this one fits on the right.
        turned = turned * 10 + reads;
        rest = Math.floor(rest / 10);
    }
    return turned !== n;
}
