/**
 * @param {number[][]} people
 * @return {boolean}
 */
function commonFreeTime(people) {
    const k = people.length;
    const starts = [];
    for (const flat of people) {
        for (let i = 0; i < flat.length; i += 2) starts.push(flat[i]);
    }
    for (const moment of starts) {
        let free = 0;
        for (const flat of people) {
            for (let i = 0; i < flat.length; i += 2) {
                if (flat[i] <= moment && moment <= flat[i + 1]) {
                    // One stretch is enough: a person counts once.
                    free++;
                    break;
                }
            }
        }
        if (free === k) return true;
    }
    return false;
}
