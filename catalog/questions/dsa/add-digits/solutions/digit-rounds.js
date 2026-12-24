function addDigits(num) {
    while (num >= 10) {
        let rest = num, total = 0;
        while (rest > 0) {
            const digit = rest % 10;
            rest = Math.floor(rest / 10);
            total += digit;
        }
        num = total;
    }
    return num;
}
