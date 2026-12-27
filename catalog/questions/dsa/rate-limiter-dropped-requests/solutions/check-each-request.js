/**
 * @param {number[]} timestamps
 * @return {number}
 */
function countDropped(timestamps) {
    const widths = [1, 10, 60];
    const limits = [3, 20, 60];
    let dropped = 0;
    for (let i = 0; i < timestamps.length; i++) {
        const t = timestamps[i];
        const counts = [0, 0, 0];
        let over = false;
        for (let k = 0; k < 3; k++) {
            for (let j = 0; j <= i; j++) {
                if (timestamps[j] > t - widths[k]) counts[k]++;
            }
            if (counts[k] > limits[k]) over = true;
        }
        if (over) dropped++;
    }
    return dropped;
}
