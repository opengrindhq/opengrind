/**
 * @param {number} n
 * @return {number[]}
 */
function beautifulArray(n) {
    let arr = [1];
    while (arr.length < n) {
        // Odd copies first, then even copies: a block of one parity never has a middle value from the other.
        arr = [
            ...arr.filter(x => 2 * x - 1 <= n).map(x => 2 * x - 1),
            ...arr.filter(x => 2 * x <= n).map(x => 2 * x),
        ];
    }
    return arr;
}
