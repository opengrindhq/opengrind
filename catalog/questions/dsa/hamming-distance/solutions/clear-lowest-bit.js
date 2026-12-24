/**
 * @param {number} x
 * @param {number} y
 * @return {number}
 */
function hammingDistance(x, y) {
    // x ^ y has a 1 exactly where the two numbers differ. Each pass clears its lowest 1, so the passes count them.
    const diff = x ^ y;
    let remaining = diff;
    let count = 0;
    while (remaining !== 0) {
        count++;
        const below = remaining - 1;
        const rest = remaining & below;
        remaining = rest;
    }
    return count;
}
