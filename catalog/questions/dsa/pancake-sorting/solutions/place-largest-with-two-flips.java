class Solution {
    private int[] flip(int[] stack, int k) {
        int[] turned = stack.clone();
        for (int j = 0; j < k; j++) turned[j] = stack[k - 1 - j];
        return turned;
    }

    public int[] pancakeSort(int[] arr) {
        int[] cur = arr.clone();
        int[] flips = new int[2 * cur.length];
        int count = 0;
        // Settle the largest unsettled value first; the values above it are already in their final places.
        for (int size = cur.length; size >= 2; size--) {
            int i = 0;
            while (cur[i] != size) i++;
            if (i == size - 1) continue;
            int[] lifted = cur;
            if (i > 0) {
                // Bring the value to the top of the stack.
                lifted = flip(cur, i + 1);
                flips[count++] = i + 1;
            }
            // Now it is on top, so one flip drops it into its own slot.
            cur = flip(lifted, size);
            flips[count++] = size;
        }
        return Arrays.copyOf(flips, count);
    }
}
