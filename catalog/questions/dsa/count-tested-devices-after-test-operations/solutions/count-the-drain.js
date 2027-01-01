/**
 * @param {number[]} batteryPercentages
 * @return {number}
 */
function countTestedDevices(batteryPercentages) {
    let testsRun = 0;
    for (let device = 0; device < batteryPercentages.length; device++) {
        // Each earlier test took one percent, until the battery was empty.
        const remaining = batteryPercentages[device] - testsRun;
        if (remaining > 0) {
            testsRun++;
        }
    }
    return testsRun;
}
