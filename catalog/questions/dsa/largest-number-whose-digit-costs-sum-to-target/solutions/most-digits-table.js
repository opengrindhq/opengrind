/**
 * @param {number[]} cost
 * @param {number} target
 * @return {string}
 */
function largestNumber(cost, target) {
    const most = new Array(target + 1).fill(-1);
    most[0] = 0;
    for (let t = 1; t <= target; t++) {
        let best = -1;
        for (let d = 1; d <= 9; d++) {
            const c = cost[d - 1];
            if (c <= t && most[t - c] >= 0) best = Math.max(best, most[t - c] + 1);
        }
        most[t] = best;
    }
    if (most[target] < 0) return "0";
    let out = "";
    let left = target;
    while (left > 0) {
        for (let d = 9; d >= 1; d--) {
            const c = cost[d - 1];
            if (c <= left && most[left - c] >= 0 && most[left - c] === most[left] - 1) {
                out += String(d);
                left -= c;
                break;
            }
        }
    }
    return out;
}
