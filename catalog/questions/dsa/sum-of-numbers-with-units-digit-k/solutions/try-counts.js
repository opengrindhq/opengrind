/**
 * @param {number} num
 * @param {number} k
 * @return {number}
 */
function minimumNumbers(num, k) {
    if (num === 0) {
        return 0;
    }
    const smallest = k === 0 ? 10 : k;
    for (let count = 1; count <= 10; count++) {
        if ((count * k - num) % 10 === 0 && count * smallest <= num) {
            return count;
        }
    }
    return -1;
}
