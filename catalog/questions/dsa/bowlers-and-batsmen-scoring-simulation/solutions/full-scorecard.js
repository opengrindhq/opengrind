/**
 * @param {number[]} bowlers
 * @param {number[]} batsmen
 * @return {number[][]}
 */
function battingStats(bowlers, batsmen) {
    const card = [];
    for (const bat of batsmen) {
        const row = [];
        card.push(row);
        const batDouble = 2 * bat;
        for (const bowl of bowlers) {
            const bowlDouble = 2 * bowl;
            let ball;
            if (bat >= bowlDouble) ball = "six";
            else if (bowl >= batDouble) ball = "out";
            else if (bat > bowl) ball = "one";
            else ball = "dot";
            row.push(ball);
        }
    }
    const count = (row, kind) => row.filter((ball) => ball === kind).length;
    const result = [];
    for (const row of card) {
        const sixes = count(row, "six");
        const ones = count(row, "one");
        const dots = count(row, "dot");
        const outs = count(row, "out");
        const runs = 6 * sixes + ones;
        const average = outs > 0 ? Math.floor(runs / outs) : 0;
        result.push([runs, dots, outs, average]);
    }
    return result;
}
