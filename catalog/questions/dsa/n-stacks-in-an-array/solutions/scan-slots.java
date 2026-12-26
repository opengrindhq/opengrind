class NStacks {
    // Each entry is null when free, or {value, stack, push order}.
    private final int[][] slots;
    private int order;

    public NStacks(int n, int s) {
        slots = new int[s][];
        order = 0;
    }

    public boolean push(int x, int m) {
        for (int i = 0; i < slots.length; i++) {
            if (slots[i] == null) {
                slots[i] = new int[] {x, m, order};
                order++;
                return true;
            }
        }
        return false;
    }

    public int pop(int m) {
        int best = -1;
        int bestOrder = -1;
        for (int i = 0; i < slots.length; i++) {
            int[] slot = slots[i];
            if (slot != null && slot[1] == m && slot[2] > bestOrder) {
                best = i;
                bestOrder = slot[2];
            }
        }
        if (best == -1) return -1;
        int value = slots[best][0];
        slots[best] = null;
        return value;
    }
}
