function countBestSelections(downloads, games, capacity) {
    const d = [...downloads].sort((a, b) => a - b);
    const g = [...games].sort((a, b) => a - b);
    let best = 0;
    for (const x of d) if (x <= capacity) best = Math.max(best, x);
    for (const y of g) if (y <= capacity) best = Math.max(best, y);
    let j = g.length - 1;
    for (const x of d) {
        while (j >= 0 && x + g[j] > capacity) j--;
        if (j >= 0) {
            const total = x + g[j];
            best = Math.max(best, total);
        }
    }
    const counts = new Map();
    for (const y of g) counts.set(y, (counts.get(y) || 0) + 1);
    let count = 0;
    for (const x of d) {
        const need = best - x;
        count += counts.get(need) || 0;
        if (x === best) count++;
    }
    for (const y of g) if (y === best) count++;
    return count;
}
