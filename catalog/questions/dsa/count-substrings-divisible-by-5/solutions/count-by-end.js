function countDivisibleByFive(s) {
    let total = 0;
    for (let end = 0; end < s.length; end++) {
        const digit = s[end];
        const starts = end + 1; // a substring ending here can start at 0, 1, ..., end
        if (digit === '0' || digit === '5') total += starts;
    }
    return total;
}
