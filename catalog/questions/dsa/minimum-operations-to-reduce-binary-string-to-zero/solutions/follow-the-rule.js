function minOperations(s) {
    let x = BigInt('0b' + s);
    let steps = 0;
    while (x !== 0n) {
        const lastDigit = x % 2n;
        if (lastDigit === 1n) {
            x -= 1n;
        } else {
            x /= 2n;
        }
        steps++;
    }
    return steps;
}
