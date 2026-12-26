/**
 * @param {number} n
 * @param {number} x
 * @return {number}
 */
function minEnd(n, x) {
    let value = x;
    for (let i = 0; i < n - 1; i++) {
        value++;
        let kept = value & x;
        while (kept !== x) {
            value++;
            kept = value & x;
        }
    }
    return value;
}
