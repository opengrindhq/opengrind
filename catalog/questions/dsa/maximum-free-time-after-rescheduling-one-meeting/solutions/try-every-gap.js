/**
 * @param {number} eventTime
 * @param {number[]} startTime
 * @param {number[]} endTime
 * @return {number}
 */
function maxFreeTime(eventTime, startTime, endTime) {
    const n = startTime.length;
    // Gap j opens when meeting j - 1 ends and closes when meeting j starts.
    const free = [];
    for (let j = 0; j <= n; j++) {
        const gapFrom = j === 0 ? 0 : endTime[j - 1];
        const gapTo = j === n ? eventTime : startTime[j];
        free.push(gapTo - gapFrom);
    }

    let best = 0;
    for (let i = 0; i < n; i++) {
        const after = i + 1; // meeting i stands between gap i and gap after
        const length = endTime[i] - startTime[i];
        let room = 0; // the longest gap that does not touch meeting i
        for (let j = 0; j <= n; j++) {
            if (j !== i && j !== after && free[j] > room) room = free[j];
        }
        const sides = free[i] + free[after];
        const opened = length <= room ? sides + length : sides;
        best = Math.max(best, opened);
    }
    return best;
}
