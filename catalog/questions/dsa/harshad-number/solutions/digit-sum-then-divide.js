function sumOfTheDigitsOfHarshadNumber(x) {
    let digitSum = 0;
    for (let rest = x; rest > 0; rest = Math.floor(rest / 10)) {
        digitSum += rest % 10;
    }
    return x % digitSum === 0 ? digitSum : -1;
}
