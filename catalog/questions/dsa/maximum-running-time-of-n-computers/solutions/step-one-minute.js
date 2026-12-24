/**
 * @param {number} n
 * @param {number[]} batteries
 * @return {number}
 */
function maxRunTime(n, batteries) {
    let best = 0; // the longest run known to work
    while (true) {
        const minutes = best + 1;
        // In a run of this length a battery can serve for at most the whole run.
        let usable = 0;
        for (const charge of batteries) usable += Math.min(charge, minutes);
        const needed = n * minutes;
        if (usable < needed) return best; // this run is too long, so every longer one is too
        best = minutes;
    }
}
