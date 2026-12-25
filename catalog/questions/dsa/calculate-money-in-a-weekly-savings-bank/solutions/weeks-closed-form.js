function totalMoney(n) {
    const weeks = Math.floor(n / 7);
    const days = n % 7;
    // Week 1 puts in 28. Each later full week puts in 7 more than the one before it.
    const base = 28 * weeks;
    const extra = (7 * weeks * (weeks - 1)) / 2;
    const full = extra + base;
    // Leftover day 1 puts in weeks + 1. Each later one puts in 1 more than the day before it.
    const flat = days * (weeks + 1);
    const climb = (days * (days - 1)) / 2;
    const partial = flat + climb;
    return full + partial;
}
