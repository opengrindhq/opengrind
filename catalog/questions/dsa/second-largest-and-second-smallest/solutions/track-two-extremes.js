function secondLargestAndSmallest(a) {
    let low1 = Infinity, low2 = Infinity, high1 = -1, high2 = -1;
    for (const x of a) {
        if (x < low1) { low2 = low1; low1 = x; }
        else if (x < low2) low2 = x;
        if (x > high1) { high2 = high1; high1 = x; }
        else if (x > high2) high2 = x;
    }
    return [high2, low2];
}
