function smallestNumber(num) {
    if (num === 0) return 0;
    const written = String(Math.abs(num));
    let digits = written.split('').sort().join('');
    if (num < 0) {
        // The bigger the size of a negative number, the smaller its value.
        digits = digits.split('').reverse().join('');
    } else {
        let first = 0;
        let lead = digits[first];
        while (lead === '0') {  // a zero can't lead
            first++;
            lead = digits[first];
        }
        digits = lead + digits.slice(0, first) + digits.slice(first + 1);
    }
    let size = 0;
    let place = 10 ** (digits.length - 1);
    for (const digit of digits) {
        const worth = Number(digit) * place;
        size += worth;
        place /= 10;
    }
    return num < 0 ? -size : size;
}
