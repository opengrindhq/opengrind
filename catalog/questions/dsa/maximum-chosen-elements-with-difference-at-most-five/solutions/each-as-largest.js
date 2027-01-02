/**
 * @param {number[]} heights
 * @return {number}
 */
function maxChosen(heights) {
    let best = 0;
    for (const largest of heights) {
        // The chosen values must lie between lowest and largest.
        const lowest = largest - 5;
        let count = 0;
        for (const height of heights) {
            if (lowest <= height && height <= largest) count++;
        }
        best = Math.max(best, count);
    }
    return best;
}
