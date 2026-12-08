function countHouses(n) {
    const ways = new Array(n + 1).fill(0);
    ways[0] = 1;
    for (let t = 1; 3 * t - 1 <= n; t++) {
        const cost = 3 * t - 1;
        for (let s = n; s >= cost; s--) ways[s] += ways[s - cost];
    }
    return ways[n];
}
