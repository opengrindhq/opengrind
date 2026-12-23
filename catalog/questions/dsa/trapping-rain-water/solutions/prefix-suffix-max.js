/**
 * @param {number[]} height
 * @return {number}
 */
function trap(height) {
    const n = height.length;
    const leftMax = new Array(n).fill(0);   // tallest column in height[0..i]
    const rightMax = new Array(n).fill(0);  // tallest column in height[i..n-1]
    leftMax[0] = height[0];
    for (let i = 1; i < n; i++) {
        leftMax[i] = Math.max(leftMax[i - 1], height[i]);
    }
    rightMax[n - 1] = height[n - 1];
    for (let i = n - 2; i >= 0; i--) {
        rightMax[i] = Math.max(rightMax[i + 1], height[i]);
    }
    let total = 0;
    for (let i = 0; i < n; i++) {
        const level = Math.min(leftMax[i], rightMax[i]);
        const water = level - height[i];
        total += water;
    }
    return total;
}
