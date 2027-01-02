/**
 * @param {number} n
 * @param {number} w
 * @param {number} maxWeight
 * @return {number}
 */
function maxContainers(n, w, maxWeight) {
    const cells = n * n;
    const allowed = Math.floor(maxWeight / w);
    const most = Math.min(cells, allowed);
    return most;
}
