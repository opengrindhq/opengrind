/**
 * @param {number[]} timeSeries
 * @param {number} duration
 * @return {number}
 */
function findPoisonedDuration(timeSeries, duration) {
    // The last strike always lasts its full duration. Each earlier one lasts until the next strike or its duration.
    let total = duration;
    for (let i = 0; i + 1 < timeSeries.length; i++) {
        total += Math.min(duration, timeSeries[i + 1] - timeSeries[i]);
    }
    return total;
}
