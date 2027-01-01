function bitOperations(n, i) {
    const digits = []; // binary digits of n, lowest position first, long enough to reach bit i
    let rest = n;
    while (rest > 0 || digits.length <= i) {
        digits.push(rest % 2);
        rest = Math.floor(rest / 2);
    }

    function rebuild(newDigit) {
        let total = 0;
        for (let position = digits.length - 1; position >= 0; position--) {
            const digit = position === i ? newDigit : digits[position];
            total = total * 2 + digit;
        }
        return total;
    }

    let count = 0;
    for (const digit of digits) count += digit;
    return [digits[i], rebuild(1), rebuild(0), rebuild(1 - digits[i]), count];
}
