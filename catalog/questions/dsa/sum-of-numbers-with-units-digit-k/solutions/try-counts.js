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
        const digit = count * k % 10;  // the last digit of any total that count numbers make
        const least = count * smallest;  // the smallest total they make
        if (digit === num % 10 && least <= num) {
            return count;
        }
    }
    return -1;
}
