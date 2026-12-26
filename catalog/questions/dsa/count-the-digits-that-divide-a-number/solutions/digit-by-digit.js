function countDigits(num) {
    const original = num;
    let count = 0;
    while (num > 0) {
        const digit = num % 10;
        const remainder = original % digit;
        if (remainder === 0) {
            count++;
        }
        num = Math.floor(num / 10);
    }
    return count;
}
