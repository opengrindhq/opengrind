function distributeCandies(n, limit) {
    const over = limit + 1; // the fewest candies that break the limit
    let count = 0;
    // Put 0, 1, 2, then 3 children over the limit. `times` holds the sign and how many groups of children there are.
    const times = [1, -3, 3, -1];
    for (let children = 0; children <= 3; children++) {
        const left = n - children * over;
        // Ways to share `left` candies among three children with no limit.
        const ways = left >= 0 ? (left + 2) * (left + 1) / 2 : 0;
        count += times[children] * ways;
    }
    return count;
}
