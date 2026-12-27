/**
 * @param {number[]} timestamps
 * @return {number}
 */
function countDropped(timestamps) {
    const widths = [1, 10, 60];
    const limits = [3, 20, 60];
    const lows = [0, 0, 0];  // where each window starts in the list
    const counts = [0, 0, 0];
    let dropped = 0;
    for (let i = 0; i < timestamps.length; i++) {
        const t = timestamps[i];
        let over = false;
        for (let k = 0; k < 3; k++) {
            // A time too old for this request is too old for every later one.
            while (timestamps[lows[k]] <= t - widths[k]) lows[k]++;
            counts[k] = i - lows[k] + 1;
            if (counts[k] > limits[k]) over = true;
        }
        if (over) dropped++;
    }
    return dropped;
}
