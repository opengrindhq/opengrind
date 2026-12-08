/**
 * @param {number} n
 * @return {number}
 */
function minSteps(n) {
    const best = new Array(n + 1).fill(0);
    for (let v = 2; v <= n; v++) {
        let here = best[v - 1] + 1;
        if (v % 2 === 0) here = Math.min(here, best[v / 2] + 1);
        if (v % 3 === 0) here = Math.min(here, best[v / 3] + 1);
        best[v] = here;
    }
    return best[n];
}
