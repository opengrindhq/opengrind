function countNumbersWithUniqueDigits(n) {
    let total = 1;  // the number zero
    let ways = 9;   // one-digit numbers: first digit 1 to 9
    let freeDigits = 9;  // digits left for the next place after the first
    for (let length = 1; length <= n; length++) {
        total += ways;
        ways *= freeDigits;
        freeDigits--;
    }
    return total;
}
