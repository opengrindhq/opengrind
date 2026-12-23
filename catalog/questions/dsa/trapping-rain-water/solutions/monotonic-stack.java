class Solution {
    public int trap(int[] height) {
        int total = 0;
        int[] stack = new int[height.length];  // indices; their heights never increase from bottom to top
        int size = 0;
        for (int i = 0; i < height.length; i++) {
            int h = height[i];
            while (size > 0 && height[stack[size - 1]] < h) {
                int floor = stack[--size];
                if (size == 0) {
                    break;  // no wall on the left: this layer runs off the left end
                }
                int left = stack[size - 1];
                int level = Math.min(height[left], h);
                int width = i - left - 1;
                int base = height[floor];
                int depth = level - base;
                int water = width * depth;
                total += water;
            }
            stack[size++] = i;
        }
        return total;
    }
}
