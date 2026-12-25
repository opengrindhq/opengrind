function countNumbersWithUniqueDigits(n) {
    let count = 0;
    for (let x = 0; x < 10 ** n; x++) {
        const digits = String(x);
        if (new Set(digits).size === digits.length) {
            count++;
        }
    }
    return count;
}
