function getMaximumConsecutive(coins) {
    const ordered = [...coins].sort((a, b) => a - b);
    let reach = 1;  // every amount below reach is makeable
    for (const c of ordered) {
        if (c > reach) break;
        reach += c;
    }
    return reach;
}
