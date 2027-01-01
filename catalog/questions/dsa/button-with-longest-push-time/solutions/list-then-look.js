/**
 * @param {number[][]} events
 * @return {number}
 */
function buttonWithLongestTime(events) {
    const times = [events[0][1]];  // the first press counts from time 0
    for (let i = 1; i < events.length; i++) {
        const previous = events[i - 1][1];
        const time = events[i][1];
        times.push(time - previous);
    }
    const longest = times.reduce((a, b) => Math.max(a, b));
    let bestIndex = Infinity;
    for (let i = 0; i < events.length; i++) {
        if (times[i] === longest) bestIndex = Math.min(bestIndex, events[i][0]);
    }
    return bestIndex;
}
