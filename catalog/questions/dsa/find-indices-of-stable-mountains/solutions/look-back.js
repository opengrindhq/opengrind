/**
 * @param {number[]} height
 * @param {number} threshold
 * @return {number[]}
 */
function stableMountains(height, threshold) {
    const stable = [];
    for (let i = 1; i < height.length; i++) {
        if (height[i - 1] > threshold) stable.push(i);
    }
    return stable;
}
