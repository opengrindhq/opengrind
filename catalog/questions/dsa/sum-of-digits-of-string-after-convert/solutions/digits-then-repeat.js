/**
 * @param {string} s
 * @param {number} k
 * @return {number}
 */
function getLucky(s, k) {
    let digits = "";
    for (const letter of s) {
        const value = letter.charCodeAt(0) - 96;
        digits += String(value);
    }
    // Round 1 reads the digits from text, because the number can have 200 of them.
    let total = 0;
    for (const digit of digits) total += Number(digit);
    // From here on, the total is small enough to be an ordinary integer.
    for (let round = 1; round < k; round++) {
        let next_total = 0;
        for (let rest = total; rest > 0; rest = Math.floor(rest / 10)) next_total += rest % 10;
        total = next_total;
    }
    return total;
}
