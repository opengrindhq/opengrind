function maximumPopulation(logs) {
    const start = 1950;
    const end = 2050;
    // A birth adds one person from that year on. A death takes one away from the year they die.
    const change = new Array(end - start + 2).fill(0);
    for (const [birth, death] of logs) {
        change[birth - start] += 1;
        change[death - start] -= 1;
    }
    let best = -1;
    let bestYear = start;
    let alive = 0;
    for (let offset = 0; offset <= end - start; offset++) {
        alive += change[offset];
        if (alive > best) {
            best = alive;
            bestYear = start + offset;
        }
    }
    return bestYear;
}
