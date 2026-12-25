/**
 * @param {number} n
 * @return {number}
 */
function pivotInteger(n) {
    for (let x = 1; x <= n; x++) {
        let left = 0;
        for (let number = 1; number <= x; number++) {
            left += number;
        }
        let right = 0;
        for (let number = x; number <= n; number++) {
            right += number;
        }
        if (left === right) {
            return x;
        }
    }
    return -1;
}
