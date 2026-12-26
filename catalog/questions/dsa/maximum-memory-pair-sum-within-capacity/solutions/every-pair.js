function countBestSelections(downloads, games, capacity) {
    // Brute force: try every item alone, then every download with every game.
    let best = 0;
    for (const x of downloads) if (x <= capacity) best = Math.max(best, x);
    for (const y of games) if (y <= capacity) best = Math.max(best, y);
    for (const x of downloads) {
        for (const y of games) {
            const total = x + y;
            if (total <= capacity) best = Math.max(best, total);
        }
    }
    let count = 0;
    for (const x of downloads) if (x === best) count++;
    for (const y of games) if (y === best) count++;
    for (const x of downloads) {
        for (const y of games) {
            if (x + y === best) count++;
        }
    }
    return count;
}
