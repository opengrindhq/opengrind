class Solution {
    public int maxShipments(int[] weight) {
        int[] stack = new int[weight.length]; // positions that can still be the nearest heavier one; the lightest is on top
        int top = 0;
        int lastEnd = -1; // where the last taken shipment ends
        int count = 0;
        for (int r = 0; r < weight.length; r++) {
            int w = weight[r];
            while (top > 0 && weight[stack[top - 1]] <= w) top--;
            int start = top > 0 ? stack[top - 1] : -1; // the nearest heavier position before r
            if (start > lastEnd) {
                count++;
                lastEnd = r;
            }
            stack[top++] = r;
        }
        return count;
    }
}
