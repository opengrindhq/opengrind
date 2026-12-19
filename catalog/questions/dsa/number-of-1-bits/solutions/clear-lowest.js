function hammingWeight(n) {
    let count = 0;
    while (n !== 0) {
        count++;
        const below = n - 1;
        const rest = n & below;
        n = rest;
    }
    return count;
}
