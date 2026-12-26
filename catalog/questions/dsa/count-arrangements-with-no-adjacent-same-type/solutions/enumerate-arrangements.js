/**
 * @param {number} a
 * @param {number} b
 * @param {number} c
 * @return {number}
 */
function countArrangements(a, b, c) {
    // go counts the ways to finish a row with a A's, b B's and c C's left.
    // last is the type of the ball just placed: 0 = A, 1 = B, 2 = C, and -1 before the first ball.
    const go = (a, b, c, last) => {
        if (a === 0 && b === 0 && c === 0) return 1;
        let total = 0;
        let ball;
        if (a > 0 && last !== 0) {
            ball = 'A'; // the ball placed next
            total += go(a - 1, b, c, 0);
        }
        if (b > 0 && last !== 1) {
            ball = 'B'; // the ball placed next
            total += go(a, b - 1, c, 1);
        }
        if (c > 0 && last !== 2) {
            ball = 'C'; // the ball placed next
            total += go(a, b, c - 1, 2);
        }
        return total;
    };
    return go(a, b, c, -1);
}
