function totalMoney(n) {
    const weeks = Math.floor(n / 7);
    const days = n % 7;
    // Full week i (counting from 0) puts in 7 * i + 28 in all.
    const full = (7 * weeks * (weeks - 1)) / 2 + 28 * weeks;
    // The leftover days start at weeks + 1 and climb by one each day.
    const partial = days * (weeks + 1) + (days * (days - 1)) / 2;
    return full + partial;
}
