function encodeNumber(num) {
    let rest = num + 1;
    const digits = [];
    while (rest > 1) {  // the last 1 left is the leading digit, which the code leaves out
        const digit = rest % 2;
        digits.push(digit);
        rest = Math.floor(rest / 2);
    }
    return digits.reverse().join('');  // the last digit was found first
}
