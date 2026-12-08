/**
 * @param {number[]} digits
 * @return {number}
 */
function totalNumbers(digits) {
    const available = new Array(10).fill(0);
    for (const d of digits) {
        available[d]++;
    }
    let count = 0;
    for (let number = 100; number < 1000; number += 2) {  // every even three-digit number
        const needed = new Array(10).fill(0);
        needed[Math.floor(number / 100)]++;
        needed[Math.floor(number / 10) % 10]++;
        needed[number % 10]++;
        let fits = true;
        for (let d = 0; d < 10; d++) {
            if (needed[d] > available[d]) {
                fits = false;
            }
        }
        if (fits) {
            count++;
        }
    }
    return count;
}
