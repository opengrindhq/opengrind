/**
 * @param {number[]} bowlers
 * @param {number[]} batsmen
 * @return {number[][]}
 */
function battingStats(bowlers, batsmen) {
    const result = [];
    for (const bat of batsmen) {
        let runs = 0, dots = 0, outs = 0;  // fresh counts for every batsman
        const batDouble = 2 * bat;
        for (const bowl of bowlers) {
            const bowlDouble = 2 * bowl;
            if (bat >= bowlDouble) runs += 6;
            else if (bowl >= batDouble) outs++;
            else if (bat > bowl) runs++;
            else dots++;
        }
        const average = outs > 0 ? Math.floor(runs / outs) : 0;
        result.push([runs, dots, outs, average]);
    }
    return result;
}
