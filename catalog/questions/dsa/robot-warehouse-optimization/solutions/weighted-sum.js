/**
 * @param {number[]} packages
 * @return {number}
 */
function minPickupCost(packages) {
    const n = packages.length;
    let fromFront = 0, units = 0;
    for (let i = 0; i < n; i++) {
        fromFront += (i + 2) * packages[i];
        units += packages[i];
    }
    return Math.min(fromFront, units * (n + 1));
}
