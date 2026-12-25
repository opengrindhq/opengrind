/**
 * @param {number} n
 * @param {number[]} left
 * @param {number[]} right
 * @return {number}
 */
function getLastMoment(n, left, right) {
    // Ants that meet turn around, which is the same as passing through each other: the positions are unchanged.
    let ants = [];
    for (const x of left) {
        if (x > 0) ants.push([x, -1]);
    }
    for (const x of right) {
        if (x < n) ants.push([x, 1]);
    }
    let last = 0;
    let t = 0;
    while (ants.length > 0) {
        t++;
        const stillWalking = [];
        for (let [x, d] of ants) {
            x += d;
            if ((d === -1 && x === 0) || (d === 1 && x === n)) {
                last = t;
            } else {
                stillWalking.push([x, d]);
            }
        }
        ants = stillWalking;
    }
    return last;
}
