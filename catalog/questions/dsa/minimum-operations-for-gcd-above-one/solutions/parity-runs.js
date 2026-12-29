function minOperations(values) {
    let g = 0;
    for (const v of values) g = gcd(g, v);
    if (g > 1) return 0;
    let oddCount = 0, oddBlocks = 0, length = 0;
    for (const v of values) {
        if (v % 2 !== 0) {
            oddCount++;
            length++;
        } else {
            if (length % 2 === 1) oddBlocks++;
            length = 0;
        }
    }
    if (length % 2 === 1) oddBlocks++;
    return (oddCount + 3 * oddBlocks) / 2;
}

function gcd(a, b) {
    while (b !== 0) {
        [a, b] = [b, a % b];
    }
    return a;
}
