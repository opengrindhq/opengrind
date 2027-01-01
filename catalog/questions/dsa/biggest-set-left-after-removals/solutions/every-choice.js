function largestSetSize(first, second) {
    const half = first.length / 2;
    const choose = (values, i, kept, ways) => {
        if (kept.length === half) {
            ways.push([...kept]);
            return;
        }
        if (i === values.length) return;
        kept.push(values[i]);
        choose(values, i + 1, kept, ways);
        kept.pop();
        choose(values, i + 1, kept, ways);
    };
    // Every way to choose which half of each list stays.
    const firstWays = [];
    const secondWays = [];
    choose(first, 0, [], firstWays);
    choose(second, 0, [], secondWays);
    let best = 0;
    for (const kept of firstWays) {
        for (const other of secondWays) {
            best = Math.max(best, new Set([...kept, ...other]).size);
        }
    }
    return best;
}
