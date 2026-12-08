class Solution {
    public int maxShipments(int[] weight) {
        int[] stack = new int[weight.length];
        int top = 0, lastEnd = -1, count = 0;
        for (int r = 0; r < weight.length; r++) {
            while (top > 0 && weight[stack[top - 1]] <= weight[r]) top--;
            if (top > 0 && stack[top - 1] > lastEnd) {
                count++;
                lastEnd = r;
            }
            stack[top++] = r;
        }
        return count;
    }
}
