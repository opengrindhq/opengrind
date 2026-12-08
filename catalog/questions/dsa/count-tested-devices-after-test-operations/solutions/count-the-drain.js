/**
 * @param {number[]} batteryPercentages
 * @return {number}
 */
function countTestedDevices(batteryPercentages) {
    let testsRun = 0;
    for (const battery of batteryPercentages) {
        // Every earlier test lowered this device by one.
        if (battery - testsRun > 0) {
            testsRun++;
        }
    }
    return testsRun;
}
