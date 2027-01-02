function maxDistinctColours(colours, k) {
    let best = 0;
    for (let start = 0; start + k <= colours.length; start++) {
        const seen = new Set();  // the different colours in this run
        let spare = -1;  // a ball whose colour the run already has
        for (let i = start; i < start + k; i++) {
            if (seen.has(colours[i])) spare = i;
            else seen.add(colours[i]);
        }
        let reach = seen.size;
        if (spare >= 0) reach++;  // repaint the spare ball in a new colour
        best = Math.max(best, reach);
    }
    return best;
}
