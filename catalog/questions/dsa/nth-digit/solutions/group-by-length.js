/**
 * @param {number} n
 * @return {number}
 */
function findNthDigit(n) {
    // The numbers with the same digit count form a group. The first is 1 to 9: nine numbers, one digit each.
    let digits = 1, count = 9, start = 1;
    while (true) {
        const size = digits * count;  // positions the group takes
        if (n <= size) break;
        n -= size;  // now counted from the start of the next group
        digits++;
        count *= 10;
        start *= 10;
    }
    const ahead = n - 1;  // digits of the group that come before the wanted one
    const before = Math.floor(ahead / digits);  // whole numbers to pass
    const place = ahead % digits;  // digits of that number to pass
    const number = start + before;
    const text = String(number);
    const digit = Number(text[place]);
    return digit;
}
