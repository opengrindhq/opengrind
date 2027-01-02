/**
 * @param {number} n
 * @param {number} w
 * @param {number} maxWeight
 * @return {number}
 */
function maxContainers(n, w, maxWeight) {
    let loaded = 0;
    let weight = 0;
    for (let number = 1; number <= n * n; number++) {
        const total = weight + w;
        if (total > maxWeight) break;
        weight = total;
        loaded = number;
    }
    return loaded;
}
