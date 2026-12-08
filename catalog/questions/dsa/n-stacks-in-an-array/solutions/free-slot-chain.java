class NStacks {
    private final int[] values;
    private final int[] next;
    private final int[] top;
    private int freeHead;

    public NStacks(int n, int s) {
        values = new int[s];
        next = new int[s];
        top = new int[n];
        Arrays.fill(top, -1);
        for (int i = 0; i < s; i++) next[i] = i + 1 < s ? i + 1 : -1;
        freeHead = 0;
    }

    public boolean push(int x, int m) {
        if (freeHead == -1) return false;
        int slot = freeHead;
        freeHead = next[slot];
        values[slot] = x;
        next[slot] = top[m];
        top[m] = slot;
        return true;
    }

    public int pop(int m) {
        int slot = top[m];
        if (slot == -1) return -1;
        top[m] = next[slot];
        next[slot] = freeHead;
        freeHead = slot;
        return values[slot];
    }
}
