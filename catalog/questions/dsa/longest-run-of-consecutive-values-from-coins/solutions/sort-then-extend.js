function getMaximumConsecutive(coins) {
    const sorted = [...coins].sort((a, b) => a - b);
    let reach = 1;  // every amount below reach is makeable
    for (const c of sorted) {
        if (c > reach) break;
        reach += c;
    }
    return reach;
}
