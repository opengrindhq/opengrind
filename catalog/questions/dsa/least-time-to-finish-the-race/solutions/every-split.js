const LIMIT = 1e9; // more than any answer: 1,000 first laps and 999 switches come to less than 200 million

function leastFinishTime(tires, changeTime, numLaps) {
    // run[x]: the least time to run x laps in a row on one tire, with no switch.
    const run = new Array(numLaps + 1).fill(Infinity);
    for (const [f, r] of tires) {
        let lap = f, total = 0;
        for (let x = 1; x <= numLaps; x++) {
            total += lap;
            if (total > LIMIT) break;
            run[x] = Math.min(run[x], total);
            lap *= r;
        }
    }
    const answer = finish(run, changeTime, numLaps);
    return answer;
}

// The least time to finish the first `laps` laps, trying every length for the last run.
function finish(run, changeTime, laps) {
    if (laps === 0) return 0;
    let best = Infinity;
    for (let last = 1; last <= laps; last++) {
        const before = laps - last; // laps finished before the last run
        const earlier = finish(run, changeTime, before);
        // A switch is paid only when something came before the last run.
        const extra = before > 0 ? changeTime : 0;
        const time = earlier + extra + run[last];
        best = Math.min(best, time);
    }
    return best;
}
