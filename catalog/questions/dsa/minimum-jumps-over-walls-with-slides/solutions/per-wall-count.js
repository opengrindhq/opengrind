/**
 * @param {number[]} heights
 * @param {number} climb
 * @param {number} slide
 * @return {number}
 */
function minJumps(heights, climb, slide) {
    const net = climb - slide;
    let total = 0;
    for (const h of heights) {
        if (h <= climb) {
            total += 1;
        } else {
            total += 1 + Math.floor((h - climb + net - 1) / net);
        }
    }
    return total;
}
