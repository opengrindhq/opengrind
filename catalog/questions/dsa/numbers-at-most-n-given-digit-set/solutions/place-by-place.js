/**
 * @param {string[]} digits
 * @param {number} n
 * @return {number}
 */
function atMostNGivenDigitSet(digits, n) {
    const s = String(n);
    const m = digits.length;
    // Every number with fewer digits than n is free to use any digit at every place.
    let shorter = 0;
    for (let length = 1; length < s.length; length++) {
        shorter += m ** length;
    }
    let total = shorter;
    for (let i = 0; i < s.length; i++) {
        // Every place before this one matches n. A smaller digit here leaves every later place free.
        const ch = s[i];
        let smaller = 0;
        let found = false;
        for (const d of digits) {
            if (d < ch) smaller++;
            if (d === ch) found = true;
        }
        const free = m ** (s.length - i - 1);
        const added = smaller * free;
        total += added;
        if (!found) return total;
    }
    // Every digit of n is in the list, so n itself can be written.
    total += 1;
    return total;
}
