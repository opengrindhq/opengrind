/**
 * @param {number[]} security
 * @param {number} time
 * @return {number[]}
 */
function goodDaysToRobBank(security, time) {
    const n = security.length;
    const days = [];
    for (let i = time; i < n - time; i++) {
        // Going back from day i: how many steps never rise, up to time of them.
        let before = 0;
        while (before < time && security[i - before - 1] >= security[i - before]) before++;
        // Going on from day i: how many steps never fall, up to time of them.
        let after = 0;
        while (after < time && security[i + after] <= security[i + after + 1]) after++;
        if (before === time && after === time) days.push(i);
    }
    return days;
}
