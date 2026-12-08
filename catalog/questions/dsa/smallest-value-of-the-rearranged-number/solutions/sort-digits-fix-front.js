function smallestNumber(num) {
    if (num === 0) return 0;
    const digits = String(Math.abs(num)).split('').sort();
    if (num < 0) {
        // The bigger the size of a negative number, the smaller its value.
        return -Number(digits.reverse().join(''));
    }
    const first = digits.findIndex(d => d !== '0');
    const lead = digits.splice(first, 1)[0];
    return Number(lead + digits.join(''));
}
