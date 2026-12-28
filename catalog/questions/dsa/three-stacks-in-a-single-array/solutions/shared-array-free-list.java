class Solution {
    public int[] threeStacks(int[] stack, int[] value) {
        int n = stack.length;
        int[] arr = new int[n];
        // nxt[slot] is the slot below it in its stack or, when the slot is free, the next free slot.
        int[] nxt = new int[n];
        for (int slot = 0; slot < n; slot++) nxt[slot] = slot + 1;
        if (n > 0) nxt[n - 1] = -1;
        int[] top = {-1, -1, -1};
        int free = 0;
        int[] out = new int[n];
        int m = 0;
        for (int i = 0; i < n; i++) {
            int s = stack[i];
            int v = value[i];
            if (v == -1) {
                if (top[s] == -1) {
                    out[m++] = -1;
                } else {
                    int slot = top[s];
                    out[m++] = arr[slot];
                    top[s] = nxt[slot];
                    nxt[slot] = free;
                    free = slot;
                }
            } else {
                int slot = free;
                free = nxt[slot];
                arr[slot] = v;
                nxt[slot] = top[s];
                top[s] = slot;
            }
        }
        return Arrays.copyOf(out, m);
    }
}
