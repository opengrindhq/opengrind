function countCompleteDayPairs(hours) {
    const seen = new Array(24).fill(0);
    let pairs = 0;
    for (const h of hours) {
        const leftover = h % 24;
        const partner = (24 - leftover) % 24;  // the last % 24 turns 24 into 0
        const found = seen[partner];
        pairs += found;
        seen[leftover]++;  // after the lookup, so an entry never pairs with itself
    }
    return pairs;
}
