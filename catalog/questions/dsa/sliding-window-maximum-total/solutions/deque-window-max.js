function maxTotal(days, window, costs) {
    const best = []; // positions still worth waiting for, costs falling from front to back
    let head = 0; // where the front of best is
    let total = 0;
    for (let i = 0; i < costs.length; i++) {
        const start = i - window + 1; // a day's range is start..i; below 0, the first range isn't full yet
        while (best.length > head && costs[best[best.length - 1]] <= costs[i]) best.pop(); // beaten
        best.push(i);
        if (best[head] < start) head++; // out of range
        if (start >= 0) {
            const pick = best[head]; // the front is the costliest in range
            total += costs[pick];
        }
    }
    return total;
}
