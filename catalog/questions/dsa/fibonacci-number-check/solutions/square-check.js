function isFibonacci(n) {
    const fives = 5 * n * n;
    const plus = isSquare(fives + 4);
    const minus = isSquare(fives - 4);
    return plus || minus;
}

function isSquare(value) {
    if (value < 0) return false;
    let root = Math.floor(Math.sqrt(value));
    while (root * root > value) root--;  // put right any rounding
    while ((root + 1) * (root + 1) <= value) root++;
    const square = root * root;
    return square === value;
}
