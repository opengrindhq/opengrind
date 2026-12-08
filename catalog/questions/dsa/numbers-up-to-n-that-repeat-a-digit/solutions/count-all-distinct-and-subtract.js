/**
 * @param {number} n
 * @return {number}
 */
function numDupDigitsAtMostN(n) {
    const digits = String(n);
    const length = digits.length;
    // Ways to fill b slots from a distinct digits, in order.
    const perm = (a, b) => {
        let result = 1;
        for (let t = 0; t < b; t++) result *= (a - t);
        return result;
    };
    let unique = 0;
    for (let size = 1; size < length; size++) {
        unique += 9 * perm(9, size - 1);
    }
    const used = new Array(10).fill(false);
    let complete = true;
    for (let i = 0; i < length; i++) {
        const digit = Number(digits[i]);
        const low = i === 0 ? 1 : 0;
        for (let c = low; c < digit; c++) {
            if (!used[c]) unique += perm(9 - i, length - i - 1);
        }
        if (used[digit]) {
            complete = false;
            break;
        }
        used[digit] = true;
    }
    if (complete) unique += 1;
    return n - unique;
}
