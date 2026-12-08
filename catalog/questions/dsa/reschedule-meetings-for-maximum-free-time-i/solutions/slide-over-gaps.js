/**
 * @param {number} eventTime
 * @param {number} k
 * @param {number[]} startTime
 * @param {number[]} endTime
 * @return {number}
 */
function maxFreeTime(eventTime, k, startTime, endTime) {
    const n = startTime.length;
    // gaps[i] is the free time just before meeting i; the last gap runs from the final meeting to the end.
    const gaps = [startTime[0]];
    for (let i = 1; i < n; i++) gaps.push(startTime[i] - endTime[i - 1]);
    gaps.push(eventTime - endTime[n - 1]);
    let window = 0;
    for (let i = 0; i <= k; i++) window += gaps[i];
    let best = window;
    for (let i = k + 1; i <= n; i++) {
        window += gaps[i] - gaps[i - k - 1];
        best = Math.max(best, window);
    }
    return best;
}
