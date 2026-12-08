/**
 * @param {string} current
 * @param {string} correct
 * @return {number}
 */
function convertTime(current, correct) {
    const toMinutes = (clock) => Number(clock.slice(0, 2)) * 60 + Number(clock.slice(3, 5));
    let gap = toMinutes(correct) - toMinutes(current);
    let operations = 0;
    for (const step of [60, 15, 5, 1]) {
        operations += Math.floor(gap / step);
        gap %= step;
    }
    return operations;
}
