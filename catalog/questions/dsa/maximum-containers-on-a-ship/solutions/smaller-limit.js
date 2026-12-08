/**
 * @param {number} n
 * @param {number} w
 * @param {number} maxWeight
 * @return {number}
 */
function maxContainers(n, w, maxWeight) {
    // The deck has n * n cells; the weight limit allows floor(maxWeight / w) whole containers.
    return Math.min(n * n, Math.floor(maxWeight / w));
}
