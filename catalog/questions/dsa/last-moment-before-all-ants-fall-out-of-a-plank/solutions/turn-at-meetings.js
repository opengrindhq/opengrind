/**
 * @param {number} n
 * @param {number[]} left
 * @param {number[]} right
 * @return {number}
 */
function getLastMoment(n, left, right) {
    const ants = [];
    for (const x of left) {
        ants.push([x, -1]);
    }
    for (const x of right) {
        ants.push([x, 1]);
    }
    ants.sort((a, b) => a[0] - b[0]);
    const at = ants.map((ant) => ant[0]); // where each ant is, from left to right
    const way = ants.map((ant) => ant[1]); // -1 walks left, 1 walks right
    let first = 0, last = at.length - 1; // the ants still on the plank
    let t = 0;
    while (true) {
        if (at[first] === 0 && way[first] === -1) {
            at[first] = null; // it fell off the left end
            first++;
        }
        if (at[last] === n && way[last] === 1) {
            at[last] = null; // it fell off the right end
            last--;
        }
        if (first > last) {
            return t;
        }
        // One second is two half steps: ants one apart meet halfway between two positions.
        for (let half = 0; half < 2; half++) {
            for (let i = first; i <= last; i++) {
                at[i] += way[i] * 0.5;
            }
            for (let i = first; i < last; i++) {
                if (at[i] === at[i + 1]) { // they met, so both turn around
                    way[i] = -1;
                    way[i + 1] = 1;
                }
            }
        }
        t++;
    }
}
