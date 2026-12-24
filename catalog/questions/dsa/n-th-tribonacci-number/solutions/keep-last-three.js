/**
 * @param {number} n
 * @return {number}
 */
function tribonacci(n) {
    let first = 0, second = 1, third = 1;  // terms 0, 1 and 2
    for (let term = 0; term < n; term++) {  // first stands on this term
        const total = first + second + third;
        first = second;
        second = third;
        third = total;
    }
    return first;
}
