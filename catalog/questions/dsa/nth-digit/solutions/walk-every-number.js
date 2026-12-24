/**
 * @param {number} n
 * @return {number}
 */
function findNthDigit(n) {
    let position = 0;  // digits written so far
    let number = 0;
    while (true) {
        number++;
        const text = String(number);
        const end = position + text.length;  // the position of this number's last digit
        if (end >= n) {
            return Number(text[n - position - 1]);
        }
        position = end;
    }
}
