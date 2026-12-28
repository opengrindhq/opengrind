/**
 * @param {number[]} chargeTimes
 * @param {number[]} runningCosts
 * @param {number} budget
 * @return {number}
 */
function maximumRobots(chargeTimes, runningCosts, budget) {
    const n = chargeTimes.length;
    // Charges that can still be the window's largest, largest first. Equal charges all stay.
    // The waiting ones are charges[head] to charges[tail - 1].
    const charges = new Array(n);
    let head = 0;
    let tail = 0;
    let left = 0;
    let runningSum = 0;
    let best = 0;
    for (let right = 0; right < n; right++) {
        const charge = chargeTimes[right];
        while (tail > head && charges[tail - 1] < charge) {
            tail--; // smaller than charge, and its robot leaves sooner
        }
        charges[tail++] = charge;
        runningSum += runningCosts[right];
        let length = right - left + 1;
        let top = charges[head];
        let cost = top + length * runningSum;
        while (cost > budget) {
            if (chargeTimes[left] === top) {
                head++; // the largest charge leaves with its robot
            }
            runningSum -= runningCosts[left];
            left++;
            length--;
            top = tail > head ? charges[head] : 0; // an empty window costs nothing
            cost = top + length * runningSum;
        }
        best = Math.max(best, length);
    }
    return best;
}
