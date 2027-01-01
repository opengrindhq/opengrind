/**
 * @param {number[]} batteryPercentages
 * @return {number}
 */
function countTestedDevices(batteryPercentages) {
    const left = batteryPercentages.slice();
    let tested = 0;
    for (let device = 0; device < left.length; device++) {
        if (left[device] > 0) {
            tested++;
            // The test drains every later device, and none goes below zero.
            for (let later = device + 1; later < left.length; later++) {
                left[later] = Math.max(0, left[later] - 1);
            }
        }
    }
    return tested;
}
