function reverseSquareEvenDigits(n) {
    let back = 0;
    let rest = n;
    while (rest > 0) {
        const taken = rest % 10;
        back = back * 10 + taken;
        rest = Math.floor(rest / 10);
    }
    const square = back * back;
    if (square === 0) return '0'; // the loop below would find no digits in 0
    let kept = '';
    let left = square;
    while (left > 0) {
        const digit = left % 10;
        if (digit % 2 === 0) {
            // The digits come out last first, so each one goes in front.
            kept = kept === '' ? String(digit) : digit + ' ' + kept;
        }
        left = Math.floor(left / 10);
    }
    return kept;
}
