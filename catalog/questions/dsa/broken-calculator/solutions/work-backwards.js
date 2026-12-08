/**
 * @param {number} startValue
 * @param {number} target
 * @return {number}
 */
function brokenCalc(startValue, target) {
    let value = target;
    let steps = 0;
    while (value > startValue) {
        // An odd target can only come from adding one; an even target can come from a double, so halve it.
        if (value % 2 === 1) {
            value += 1;
        } else {
            value = Math.floor(value / 2);
        }
        steps++;
    }
    // Below the start, the only way left is to subtract the gap.
    return steps + (startValue - value);
}
