/**
 * @param {number} n
 * @return {number}
 */
function minSteps(n) {
    const best = new Array(n + 1).fill(0);  // best[v]: fewest moves from v to 1
    for (let v = 2; v <= n; v++) {
        let here = best[v - 1] + 1;
        if (v % 2 === 0) {
            const half = v / 2;
            here = Math.min(here, best[half] + 1);
        }
        if (v % 3 === 0) {
            const third = v / 3;
            here = Math.min(here, best[third] + 1);
        }
        best[v] = here;
    }
    return best[n];
}
