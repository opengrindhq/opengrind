function mostVisited(n, rounds) {
    const start = rounds[0];
    const end = rounds[rounds.length - 1];
    const result = [];
    for (let sector = 1; sector <= n; sector++) {
        // When start is above end, the last lap passes sector n and continues from sector 1.
        const busiest = start <= end
            ? sector >= start && sector <= end
            : sector >= start || sector <= end;
        if (busiest) result.push(sector);
    }
    return result;
}
