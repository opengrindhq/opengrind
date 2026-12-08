class NQueues {
    private final int[] values;
    private final int[] next;
    private final int[] head;
    private final int[] tail;
    private int freeSlot;

    public NQueues(int n, int s) {
        values = new int[s];
        next = new int[s];
        for (int i = 0; i < s; i++) next[i] = i + 1;
        next[s - 1] = -1;
        head = new int[n];
        tail = new int[n];
        Arrays.fill(head, -1);
        Arrays.fill(tail, -1);
        freeSlot = 0;
    }

    public boolean enqueue(int x, int m) {
        if (freeSlot == -1) return false;
        int slot = freeSlot;
        freeSlot = next[slot];
        values[slot] = x;
        next[slot] = -1;
        if (tail[m] == -1) head[m] = slot;
        else next[tail[m]] = slot;
        tail[m] = slot;
        return true;
    }

    public int dequeue(int m) {
        int slot = head[m];
        if (slot == -1) return -1;
        int x = values[slot];
        head[m] = next[slot];
        if (head[m] == -1) tail[m] = -1;
        next[slot] = freeSlot;
        freeSlot = slot;
        return x;
    }
}
