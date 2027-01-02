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

    // right[k]: the longest gap to the right of meeting k, leaving out the one that touches it
    const right = new Array(n).fill(0);
    for (let k = n - 2; k >= 0; k--) {
        const touching = k + 1, enters = k + 2; // gap touching is beside meeting k, so gap enters is the first that counts
        right[k] = Math.max(right[touching], free[enters]);
    }

    let best = 0;
    let left = 0; // the longest gap to the left of meeting i, leaving out the one that touches it
    for (let i = 0; i < n; i++) {
        const after = i + 1; // meeting i stands between gap i and gap after
        const length = endTime[i] - startTime[i];
        const room = Math.max(left, right[i]);
        const sides = free[i] + free[after];
        const opened = length <= room ? sides + length : sides;
        best = Math.max(best, opened);
        left = Math.max(left, free[i]);
    }
    return best;
}
