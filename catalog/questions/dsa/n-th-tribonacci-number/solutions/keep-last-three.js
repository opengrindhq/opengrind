/**
 * @param {number} n
 * @return {number}
 */
function tribonacci(n) {
    let first = 0, second = 1, third = 1;
    for (let i = 0; i < n; i++) {
        const next = first + second + third;
        first = second;
        second = third;
        third = next;
    }
    return first;
}
