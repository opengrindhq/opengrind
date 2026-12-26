function numFriendRequests(ages) {
    const count = new Array(121).fill(0);
    for (const age of ages) count[age]++;
    let total = 0;
    for (let x = 1; x <= 120; x++) {
        if (count[x] === 0) continue;
        const limit = Math.floor(x / 2) + 7;  // y is a whole number, so rounding the limit down changes nothing
        for (let y = 1; y <= x; y++) {
            if (y <= limit || (y > 100 && x < 100)) continue;
            const sameAge = y === x ? 1 : 0;  // a person never asks themselves
            const sent = count[x] * (count[y] - sameAge);
            total += sent;
        }
    }
    return total;
}
