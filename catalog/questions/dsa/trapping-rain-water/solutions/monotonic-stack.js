/**
 * @param {number[]} height
 * @return {number}
 */
function trap(height) {
    let total = 0;
    const stack = [];  // indices; their heights never increase from bottom to top
    for (let i = 0; i < height.length; i++) {
        const h = height[i];
        while (stack.length > 0 && height[stack[stack.length - 1]] < h) {
            const floor = stack.pop();
            if (stack.length === 0) {
                break;  // no wall on the left: this layer runs off the left end
            }
            const left = stack[stack.length - 1];
            const level = Math.min(height[left], h);
            const width = i - left - 1;
            const base = height[floor];
            const depth = level - base;
            const water = width * depth;
            total += water;
        }
        stack.push(i);
    }
    return total;
}
