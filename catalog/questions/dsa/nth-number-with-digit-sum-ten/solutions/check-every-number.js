function digitSum(x) {
    let total = 0;
    while (x > 0) {
        total += x % 10;
        x = Math.floor(x / 10);
    }
    return total;
}

function nthNumber(n) {
    let cur = 0;
    for (let found = 1; found <= n; found++) {
        // Go up one at a time to the next number whose digits add up to 10.
        cur++;
        while (digitSum(cur) !== 10) cur++;
    }
    return String(cur);
}
