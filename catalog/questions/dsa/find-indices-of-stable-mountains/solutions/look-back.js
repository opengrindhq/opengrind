/**
 * @param {number[]} height
 * @param {number} threshold
 * @return {number[]}
 */
function stableMountains(height, threshold) {
    const stable = [];
    for (let i = 1; i < height.length; i++) {
        const front = i - 1;
        if (height[front] > threshold) stable.push(i);
    }
    return stable;
}
