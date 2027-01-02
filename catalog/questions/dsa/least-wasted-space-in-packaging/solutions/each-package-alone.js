/**
 * @param {number[]} packages
 * @param {number[][]} boxes
 * @return {number}
 */
function minWastedSpace(packages, boxes) {
    const MOD = 1000000007;
    let best = -1; // -1: no supplier holds every package yet
    for (const sizes of boxes) {
        let waste = 0;
        for (const size of packages) {
            let chosen = -1; // the smallest box of this supplier that holds the package
            for (const box of sizes) {
                if (box >= size && (chosen === -1 || box < chosen)) chosen = box;
            }
            if (chosen === -1) {
                waste = -1; // no box holds this package, so the supplier is out
                break;
            }
            const gap = chosen - size;
            waste += gap;
        }
        if (waste !== -1 && (best === -1 || waste < best)) best = waste;
    }
    return best === -1 ? -1 : best % MOD;
}
