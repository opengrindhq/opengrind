function countGcdPairs(low, high, g) {
    let total = 0;
    for (let x = low; x <= high; x++) {
        for (let y = low; y <= high; y++) {
            const divisor = gcd(x, y);
            if (divisor === g) total++;
        }
    }
    return total;
}

function gcd(a, b) {
    while (b !== 0) {
        [a, b] = [b, a % b];
    }
    return a;
}
