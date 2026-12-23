/**
 * @param {number[]} height
 * @return {number}
 */
function trap(height) {
    const n = height.length;
    let total = 0;
    for (let i = 0; i < n; i++) {
        // Both scans include column i itself, so the level is never below height[i]
        // and no clamping at zero is needed.
        let leftMax = 0;
        for (let j = 0; j <= i; j++) {
            leftMax = Math.max(leftMax, height[j]);
        }
        let rightMax = 0;
        for (let j = i; j < n; j++) {
            rightMax = Math.max(rightMax, height[j]);
        }
        const level = Math.min(leftMax, rightMax);
        const water = level - height[i];
        total += water;
    }
    return total;
}
