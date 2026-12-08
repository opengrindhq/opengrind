function isHappy(n) {
    const digitSquareSum = (x) => {
        let total = 0;
        while (x > 0) {
            const digit = x % 10;
            total += digit * digit;
            x = Math.floor(x / 10);
        }
        return total;
    };

    let slow = n;
    let fast = digitSquareSum(n);
    while (fast !== 1 && slow !== fast) {
        slow = digitSquareSum(slow);
        fast = digitSquareSum(digitSquareSum(fast));
    }
    return fast === 1;
}
