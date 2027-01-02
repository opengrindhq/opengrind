function countDistributions(n) {
    if (n < 3) return 0;
    let count = (n - 1) * (n - 2) / 2;
    const high = Math.floor((n - 1) / 2);
    for (let pair = 1; pair <= high; pair++) {
        const third = n - 2 * pair;
        if (third < pair) count -= 3;
        else if (third === pair) count -= 1;
    }
    return count;
}
