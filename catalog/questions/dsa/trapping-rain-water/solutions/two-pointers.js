/**
 * @param {number[]} height
 * @return {number}
 */
function trap(height) {
    let left = 0, right = height.length - 1;
    let leftMax = 0, rightMax = 0;
    let total = 0;
    while (left < right) {
        // The shorter side's level is settled: the column under the other
        // pointer is at least as tall as everything seen from this side.
        if (height[left] < height[right]) {
            const h = height[left];
            leftMax = Math.max(leftMax, h);
            const water = leftMax - h;
            total += water;
            left++;
        } else {
            const h = height[right];
            rightMax = Math.max(rightMax, h);
            const water = rightMax - h;
            total += water;
            right--;
        }
    }
    return total;
}
