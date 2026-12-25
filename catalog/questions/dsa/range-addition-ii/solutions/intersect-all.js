function maxCount(m, n, ops) {
    let minR = m;
    let minC = n;
    // A cell is in every operation when its row number is less than every a and its column number less than every b.
    for (const [a, b] of ops) {
        if (a < minR) {
            minR = a;
        }
        if (b < minC) {
            minC = b;
        }
    }
    return minR * minC;
}
