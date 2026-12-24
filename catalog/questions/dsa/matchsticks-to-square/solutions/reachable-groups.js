/**
 * @param {number[]} matchsticks
 * @return {boolean}
 */
function makesquare(matchsticks) {
    const n = matchsticks.length;
    let total = 0;
    for (const m of matchsticks) {
        total += m;
    }
    if (total % 4 !== 0) {
        return false;
    }
    const side = total / 4;
    const full = 1 << n;
    // sums[group] is the total length of the sticks in the group.
    const sums = new Array(full).fill(0);
    for (let group = 1; group < full; group++) {
        sums[group] = sums[group & (group - 1)] + matchsticks[31 - Math.clz32(group & -group)];
    }
    // reach[group]: these sticks can be laid on the sides in some order, none overfilled.
    const reach = new Array(full).fill(false);
    reach[0] = true;
    for (let group = 0; group < full; group++) {
        if (!reach[group]) {
            continue;
        }
        const filled = sums[group] % side; // what the current side holds
        const room = side - filled;
        for (let i = 0; i < n; i++) {
            const bit = 1 << i;
            if (!(group & bit) && matchsticks[i] <= room) {
                reach[group | bit] = true;
            }
        }
    }
    return reach[full - 1];
}
