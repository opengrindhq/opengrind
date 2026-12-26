/**
 * @param {number[]} capacity
 * @param {number[]} rocks
 * @param {number} additionalRocks
 * @return {number}
 */
function maximumBags(capacity, rocks, additionalRocks) {
    // How many more rocks each bag needs to be full.
    const gaps = capacity.map((c, i) => c - rocks[i]);
    const waiting = gaps.map((_, i) => i); // the bags not filled yet

    let left = additionalRocks;
    let full = 0;
    while (waiting.length > 0) {
        // Look at every waiting bag to find the cheapest one to finish.
        let best = waiting[0];
        for (const bag of waiting) {
            if (gaps[bag] < gaps[best]) best = bag;
        }
        const gap = gaps[best];
        if (gap > left) break;
        left -= gap;
        full++;
        waiting.splice(waiting.indexOf(best), 1);
    }
    return full;
}
