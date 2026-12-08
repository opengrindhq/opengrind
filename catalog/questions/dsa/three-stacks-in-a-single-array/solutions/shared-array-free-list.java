class Solution {
    public int[] threeStacks(int[] stack, int[] value) {
        int n = stack.length;
        int[] arr = new int[n];
        int[] nxt = new int[n];
        for (int i = 0; i < n; i++) nxt[i] = i + 1;
        if (n > 0) nxt[n - 1] = -1;
        int[] top = {-1, -1, -1};
        int[] res = new int[n];
        int m = 0;
        int freeHead = 0;
        for (int q = 0; q < n; q++) {
            int s = stack[q];
            if (value[q] == -1) {
                if (top[s] == -1) {
                    res[m++] = -1;
                } else {
                    int i = top[s];
                    res[m++] = arr[i];
                    top[s] = nxt[i];
                    nxt[i] = freeHead;
                    freeHead = i;
                }
            } else {
                int i = freeHead;
                freeHead = nxt[i];
                arr[i] = value[q];
                nxt[i] = top[s];
                top[s] = i;
            }
        }
        return Arrays.copyOf(res, m);
    }
}
