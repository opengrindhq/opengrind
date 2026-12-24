/**
 * @param {number} startValue
 * @param {number} target
 * @return {number}
 */
function brokenCalc(startValue, target) {
    let value = target;
    let steps = 0;
    while (value > startValue) {
        steps++;
        if (value % 2 === 1) {
            // A double is never odd, so the last press was a subtract. Undo it.
            value += 1;
        } else {
            // Undo a double. Any adds can wait: they are cheaper after the halving.
            value = value / 2;
        }
    }
    // Now the target is no bigger than the start, and only subtracts go down.
    const gap = startValue - value;
    const presses = steps + gap;
    return presses;
}
