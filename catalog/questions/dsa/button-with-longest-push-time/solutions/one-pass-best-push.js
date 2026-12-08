/**
 * @param {number[][]} events
 * @return {number}
 */
function buttonWithLongestTime(events) {
    let bestIndex = -1, bestTime = -1, previous = 0;
    for (const [index, time] of events) {
        const pushed = time - previous;
        previous = time;
        if (pushed > bestTime || (pushed === bestTime && index < bestIndex)) {
            bestIndex = index;
            bestTime = pushed;
        }
    }
    return bestIndex;
}
