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

    let firstTotal = 0;
    for (let i = 0; i <= k; i++) firstTotal += gaps[i];
    let window = firstTotal;
    let best = firstTotal;
    for (let right = k + 1; right <= n; right++) {
        const out = right - k - 1;
        const entering = gaps[right];
        const leaving = gaps[out];
        window += entering - leaving;
        best = Math.max(best, window);
    }
    return best;
}
