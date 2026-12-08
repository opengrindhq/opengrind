/**
 * @param {number[]} digits
 * @return {number[]}
 */
function findEvenNumbers(digits) {
    const supply = new Array(10).fill(0);
    for (const d of digits) supply[d]++;
    const result = [];
    // Starting at 100 and stepping by 2 keeps the candidates even, with no leading zero, and in order.
    for (let number = 100; number < 1000; number += 2) {
        const need = new Array(10).fill(0);
        need[Math.floor(number / 100)]++;
        need[Math.floor(number / 10) % 10]++;
        need[number % 10]++;
        if (need.every((count, d) => count <= supply[d])) result.push(number);
    }
    return result;
}
