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
    // Shorter numbers: the first digit has 9 choices, then the rest come from the other 9 digits.
    let shorter = 0;
    for (let size = 1; size < length; size++) {
        shorter += 9 * perm(9, size - 1);
    }
    let unique = shorter;
    // Same length as n: keep the prefix that matches n, then pick a smaller digit at the next position.
    const used = new Array(10).fill(false);
    let complete = true;
    for (let i = 0; i < length; i++) {
        const digit = Number(digits[i]);
        const low = i === 0 ? 1 : 0;
        let choices = 0;
        for (let c = low; c < digit; c++) {
            if (!used[c]) choices++;
        }
        const ways = perm(9 - i, length - i - 1); // to fill every place after this one
        const added = choices * ways;
        unique += added;
        if (used[digit]) {
            complete = false;
            break;
        }
        used[digit] = true;
    }
    if (complete) unique += 1; // n itself has all different digits
    const repeats = n - unique;
    return repeats;
}
