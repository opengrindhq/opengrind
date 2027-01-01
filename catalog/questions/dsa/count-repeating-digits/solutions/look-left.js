function countRepeatingDigits(n) {
    const digits = String(n);
    let repeats = 0;
    for (let i = 0; i < digits.length; i++) {
        const digit = digits[i];
        for (let j = 0; j < i; j++) {
            if (digits[j] === digit) {
                repeats++;
                break;
            }
        }
    }
    return repeats;
}
