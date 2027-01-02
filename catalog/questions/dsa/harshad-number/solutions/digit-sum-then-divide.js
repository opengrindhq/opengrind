function sumOfTheDigitsOfHarshadNumber(x) {
    let digitSum = 0;
    let rest = x;
    while (rest > 0) {
        const digit = rest % 10;
        digitSum += digit;
        rest = Math.floor(rest / 10);
    }
    const leftOver = x % digitSum;
    return leftOver === 0 ? digitSum : -1;
}
