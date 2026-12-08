function leastFinishTime(tires, changeTime, numLaps) {
    // A lap after the first of a run that costs more than a change plus the cheapest first lap is never worth running.
    let cap = Infinity;
    for (const tire of tires) cap = Math.min(cap, tire[0]);
    cap += changeTime;
    // run[x]: the least time to run x laps in a row on one tire, with no change.
    const run = new Array(numLaps + 1).fill(Infinity);
    for (const [f, r] of tires) {
        let lap = f, total = 0;
        for (let x = 1; x <= numLaps; x++) {
            if (x > 1 && lap > cap) break;
            total += lap;
            run[x] = Math.min(run[x], total);
            lap *= r;
        }
    }
    // best[i]: the least time to finish the first i laps, ending a run exactly there.
    const best = new Array(numLaps + 1).fill(Infinity);
    best[0] = 0;
    for (let i = 1; i <= numLaps; i++) {
        for (let x = 1; x <= i; x++) {
            // Every run after the first starts with a change.
            const extra = i > x ? changeTime : 0;
            best[i] = Math.min(best[i], best[i - x] + extra + run[x]);
        }
    }
    return best[numLaps];
}
