/**
 * @param {number[]} chargeTimes
 * @param {number[]} runningCosts
 * @param {number} budget
 * @return {number}
 */
function maximumRobots(chargeTimes, runningCosts, budget) {
    const n = chargeTimes.length;
    // Charge times still in the window, largest first, kept in an array with a head and a tail.
    const charges = new Array(n);
    let head = 0;
    let tail = 0;
    let left = 0;
    let runningSum = 0;
    let best = 0;
    for (let right = 0; right < n; right++) {
        while (tail > head && charges[tail - 1] < chargeTimes[right]) {
            tail--;
        }
        charges[tail++] = chargeTimes[right];
        runningSum += runningCosts[right];
        while (tail > head && charges[head] + (right - left + 1) * runningSum > budget) {
            if (chargeTimes[left] === charges[head]) {
                head++;
            }
            runningSum -= runningCosts[left];
            left++;
        }
        best = Math.max(best, right - left + 1);
    }
    return best;
}
