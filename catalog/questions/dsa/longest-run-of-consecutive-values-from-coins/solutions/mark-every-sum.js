function getMaximumConsecutive(coins) {
    let total = 0;
    for (const c of coins) total += c;
    const can = new Array(total + 1).fill(false);
    can[0] = true;  // the empty choice
    for (const c of coins) {
        // Go down from the total so each coin is used at most once.
        for (let s = total; s >= c; s--) {
            if (!can[s] && can[s - c]) can[s] = true;
        }
    }
    let m = 0;
    while (m <= total && can[m]) m++;
    return m;
}
