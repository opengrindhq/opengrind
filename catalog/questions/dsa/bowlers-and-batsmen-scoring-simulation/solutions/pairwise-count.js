/**
 * @param {number[]} bowlers
 * @param {number[]} batsmen
 * @return {number[][]}
 */
function battingStats(bowlers, batsmen) {
    const result = [];
    for (const bat of batsmen) {
        let runs = 0, dots = 0, outs = 0;
        for (const bowl of bowlers) {
            if (bat >= 2 * bowl) runs += 6;
            else if (bowl >= 2 * bat) outs++;
            else if (bat > bowl) runs++;
            else dots++;
        }
        const avg = outs ? Math.floor(runs / outs) : 0;
        result.push([runs, dots, outs, avg]);
    }
    return result;
}
