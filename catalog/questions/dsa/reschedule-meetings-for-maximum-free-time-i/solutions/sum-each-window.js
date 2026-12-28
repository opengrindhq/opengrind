/**
 * @param {number} eventTime
 * @param {number} k
 * @param {number[]} startTime
 * @param {number[]} endTime
 * @return {number}
 */
function maxFreeTime(eventTime, k, startTime, endTime) {
    const n = startTime.length;
    const freeFrom = [0, ...endTime]; // gap i opens when meeting i - 1 ends; gap 0 opens with the event
    const freeTo = [...startTime, eventTime]; // gap i closes when meeting i starts; gap n closes with the event
    const gaps = [];
    for (let i = 0; i <= n; i++) gaps.push(freeTo[i] - freeFrom[i]);

    let best = 0;
    for (let first = 0; first <= n - k; first++) {
        const last = first + k; // moving the k meetings between gaps first and last joins those gaps
        let total = 0;
        for (let i = first; i <= last; i++) total += gaps[i];
        best = Math.max(best, total);
    }
    return best;
}
