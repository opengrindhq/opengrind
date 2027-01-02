function sumOfTheDigitsOfHarshadNumber(x) {
    let digitSum = 0;
    let rest = x;
    while (rest > 0) {
        const digit = rest % 10;
        digitSum += digit;
        rest = Math.floor(rest / 10);
    }
    let reached = 0;
    while (reached < x) {
        reached += digitSum;
    }
    return reached === x ? digitSum : -1;
}
