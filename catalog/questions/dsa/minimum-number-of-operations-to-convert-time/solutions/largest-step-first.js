/**
 * @param {string} current
 * @param {string} correct
 * @return {number}
 */
function convertTime(current, correct) {
    const toMinutes = (clock) => Number(clock.slice(0, 2)) * 60 + Number(clock.slice(3, 5));
    const gap = toMinutes(correct) - toMinutes(current);
    let left = gap;
    let operations = 0;
    for (const step of [60, 15, 5, 1]) {
        const count = Math.floor(left / step); // as many of this size as fit
        operations += count;
        left %= step; // less than one step of this size remains
    }
    return operations;
}
