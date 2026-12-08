/**
 * @param {number[]} capacity
 * @param {number[]} rocks
 * @param {number} additionalRocks
 * @return {number}
 */
function maximumBags(capacity, rocks, additionalRocks) {
    // How many more rocks each bag needs to be full, cheapest first.
    const gaps = capacity.map((c, i) => c - rocks[i]);
    gaps.sort((a, b) => a - b);

    let left = additionalRocks;
    let full = 0;
    for (const gap of gaps) {
        if (gap > left) break;
        left -= gap;
        full++;
    }
    return full;
}
