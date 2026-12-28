function magicalString(n) {
    const digits = [1, 2, 2];
    let length = 3, reader = 2, nextDigit = 1;
    while (length < n) {
        const copies = digits[reader];
        const block = Array(copies).fill(nextDigit);
        digits.push(...block);
        length = digits.length;
        nextDigit = 3 - nextDigit;
        reader++;
    }

    let ones = 0;
    for (let k = 0; k < n; k++) {
        if (digits[k] === 1) ones++;
    }
    return ones;
}
