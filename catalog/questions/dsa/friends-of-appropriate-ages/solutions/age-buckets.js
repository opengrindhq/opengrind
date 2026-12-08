function numFriendRequests(ages) {
    const count = new Array(121).fill(0);
    for (const age of ages) count[age]++;
    let total = 0;
    for (let x = 1; x <= 120; x++) {
        if (count[x] === 0) continue;
        for (let y = 1; y <= x; y++) {
            // Half of x plus seven, doubled to stay in whole numbers.
            if (2 * y <= x + 14 || (y > 100 && x < 100)) continue;
            const sameAge = y === x ? 1 : 0;  // a person never asks themselves
            total += count[x] * (count[y] - sameAge);
        }
    }
    return total;
}
