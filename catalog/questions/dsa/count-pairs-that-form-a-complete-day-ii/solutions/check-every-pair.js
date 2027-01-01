/**
 * @param {number[]} hours
 * @return {number}
 */
function countCompleteDayPairs(hours) {
    let pairs = 0;
    for (let i = 0; i < hours.length - 1; i++) {
        for (let j = i + 1; j < hours.length; j++) {
            const combined = hours[i] + hours[j];
            const over = combined % 24;  // hours past the last whole day
            if (over === 0) pairs++;
        }
    }
    return pairs;
}
