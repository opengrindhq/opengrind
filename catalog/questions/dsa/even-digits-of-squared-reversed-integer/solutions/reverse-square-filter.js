function reverseSquareEvenDigits(n) {
    const text = String(n);
    const flipped = text.split('').reverse().join('');
    const back = Number(flipped); // a number has no leading zeros, so they drop away here
    const square = String(back * back);
    const kept = [];
    for (const digit of square) {
        if ('02468'.includes(digit)) kept.push(digit);
    }
    return kept.join(' ');
}
