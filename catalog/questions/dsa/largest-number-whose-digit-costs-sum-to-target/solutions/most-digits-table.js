/**
 * @param {number[]} cost
 * @param {number} target
 * @return {string}
 */
function largestNumber(cost, target) {
    const most = new Array(target + 1).fill(-1);
    most[0] = 0;
    for (let t = 1; t <= target; t++) {
        for (let d = 1; d <= 9; d++) {
            const c = cost[d - 1];
            if (c <= t && most[t - c] >= 0) most[t] = Math.max(most[t], most[t - c] + 1);
        }
    }
    if (most[target] < 0) return "0";
    let out = "";
    let t = target;
    while (t > 0) {
        for (let d = 9; d >= 1; d--) {
            const c = cost[d - 1];
            if (c <= t && most[t - c] >= 0 && most[t - c] === most[t] - 1) {
                out += String(d);
                t -= c;
                break;
            }
        }
    }
    return out;
}
