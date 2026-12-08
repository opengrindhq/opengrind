/**
 * @param {number} n
 * @return {number[]}
 */
function evenOddDigitSums(n) {
    let evenSum = 0, oddSum = 0;
    do {
        const digit = n % 10;
        if (digit % 2 === 0) evenSum += digit; else oddSum += digit;
        n = Math.floor(n / 10);
    } while (n > 0);
    return [evenSum, oddSum];
}
