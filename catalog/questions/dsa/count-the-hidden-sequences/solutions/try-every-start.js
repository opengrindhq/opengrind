/**
 * @param {number[]} differences
 * @param {number} lower
 * @param {number} upper
 * @return {number}
 */
function numberOfArrays(differences, lower, upper) {
    let ways = 0;
    for (let first = lower; first <= upper; first++) {
        let value = first;
        let fits = true;
        for (const step of differences) {
            value += step;
            if (value < lower || value > upper) {
                fits = false;
                break;
            }
        }
        if (fits) ways++;
    }
    return ways;
}
