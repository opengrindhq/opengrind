/**
 * @param {number} n
 * @return {number}
 */
function fib(n) {
    let older = 0, newer = 1;  // the values at positions 0 and 1
    for (let position = 0; position < n; position++) {  // older stands on this position
        const total = older + newer;
        older = newer;
        newer = total;
    }
    return older;
}
