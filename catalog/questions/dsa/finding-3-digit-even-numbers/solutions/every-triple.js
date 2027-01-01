/**
 * @param {number[]} digits
 * @return {number[]}
 */
function findEvenNumbers(digits) {
    const n = digits.length;
    const found = new Set();
    for (let i = 0; i < n; i++) {
        for (let j = 0; j < n; j++) {
            for (let k = 0; k < n; k++) {
                if (i === j || j === k || i === k) continue; // one position can't fill two places
                const number = 100 * digits[i] + 10 * digits[j] + digits[k];
                if (number >= 100 && number % 2 === 0) found.add(number);
            }
        }
    }
    return [...found].sort((a, b) => a - b);
}
