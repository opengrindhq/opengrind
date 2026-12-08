function countDivisibleByFive(s) {
    let total = 0;
    for (let j = 0; j < s.length; j++) {
        if (s[j] === '0' || s[j] === '5') total += j + 1;
    }
    return total;
}
