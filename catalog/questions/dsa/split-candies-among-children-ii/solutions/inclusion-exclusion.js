function distributeCandies(n, limit) {
    // Ways to give `total` candies to three children with no cap.
    const ways = (total) => (total >= 0 ? (total + 2) * (total + 1) / 2 : 0);
    const over = limit + 1;
    return ways(n) - 3 * ways(n - over) + 3 * ways(n - 2 * over) - ways(n - 3 * over);
}
