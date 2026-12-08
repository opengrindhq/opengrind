/**
 * @param {number[]} timestamps
 * @return {number}
 */
function countDropped(timestamps) {
    const widths = [1, 10, 60];
    const limits = [3, 20, 60];
    const lows = [0, 0, 0];
    let dropped = 0;
    for (let i = 0; i < timestamps.length; i++) {
        const t = timestamps[i];
        let over = false;
        for (let k = 0; k < 3; k++) {
            while (timestamps[lows[k]] <= t - widths[k]) lows[k]++;
            if (i - lows[k] + 1 > limits[k]) over = true;
        }
        if (over) dropped++;
    }
    return dropped;
}
