/**
 * @param {number[]} values
 * @return {string}
 */
function setGameWinner(values) {
    const gcd = (a, b) => (b === 0 ? a : gcd(b, a % b));
    let g = 0, biggest = 0;
    for (const v of values) {
        g = gcd(g, v);
        biggest = Math.max(biggest, v);
    }
    // The finished set is every multiple of g up to the largest value; each move adds one of them.
    const finished = biggest / g;
    const moves = finished - values.length;
    return moves % 2 === 1 ? "Alice" : "Bob";
}
