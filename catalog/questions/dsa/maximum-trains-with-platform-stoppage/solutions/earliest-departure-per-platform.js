function maxStoppages(trains, platforms) {
    const byPlatform = Array.from({length: platforms + 1}, () => []);
    for (const [arrival, departure, platform] of trains) {
        byPlatform[platform].push([departure, arrival]);
    }
    let total = 0;
    for (const pairs of byPlatform) {
        pairs.sort((x, y) => x[0] - y[0]);
        let lastEnd = -1;
        for (const [departure, arrival] of pairs) {
            if (arrival >= lastEnd) {
                total++;
                lastEnd = departure;
            }
        }
    }
    return total;
}
