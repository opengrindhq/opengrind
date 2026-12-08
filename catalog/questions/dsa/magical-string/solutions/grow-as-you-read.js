function magicalString(n) {
    const digits = [1, 2, 2];
    let reader = 2, nextDigit = 1;
    while (digits.length < n) {
        const copies = digits[reader];
        for (let k = 0; k < copies; k++) digits.push(nextDigit);
        nextDigit = 3 - nextDigit;
        reader++;
    }
    let ones = 0;
    for (let k = 0; k < n; k++) {
        if (digits[k] === 1) ones++;
    }
    return ones;
}
