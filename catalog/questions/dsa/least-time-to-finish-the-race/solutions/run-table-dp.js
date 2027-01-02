function leastFinishTime(tires, changeTime, numLaps) {
    // After a run's first lap, a lap that costs more than a switch plus the cheapest first lap is never worth running.
    let cheapest = Infinity;
    for (const tire of tires) cheapest = Math.min(cheapest, tire[0]);
    const cap = changeTime + cheapest;
    // run[x]: the least time to run x laps in a row on one tire, with no switch.
    const run = new Array(numLaps + 1).fill(Infinity);
    for (const [f, r] of tires) {
        let lap = f, total = 0;
        for (let x = 1; x <= numLaps; x++) {
            if (x > 1) {
                lap *= r;
                if (lap > cap) break;
            }
            total += lap;
            run[x] = Math.min(run[x], total);
        }
    }
    // best[i]: the least time to finish the first i laps.
    const best = new Array(numLaps + 1).fill(Infinity);
    best[0] = 0;
    for (let i = 1; i <= numLaps; i++) {
        for (let last = 1; last <= i; last++) {
            const before = i - last; // laps finished before the last run
            // Every run after the first starts with a switch.
            const extra = before > 0 ? changeTime : 0;
            const time = best[before] + extra + run[last];
            best[i] = Math.min(best[i], time);
        }
    }
    return best[numLaps];
}
