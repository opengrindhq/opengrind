function kthLuckyNumber(k) {
    let place = k + 1;
    const digits = [];
    while (place > 1) {
        const digit = place % 2 === 1 ? '7' : '4';
        digits.push(digit);
        place = Math.floor(place / 2);
    }
    digits.reverse();
    return digits.join('');
}
