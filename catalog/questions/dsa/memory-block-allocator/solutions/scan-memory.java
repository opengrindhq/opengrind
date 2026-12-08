class Allocator {
    private final int[] owner;  // 0 means the unit is free

    public Allocator(int n) {
        owner = new int[n];
    }

    public int allocate(int size, int mId) {
        int run = 0;
        for (int i = 0; i < owner.length; i++) {
            run = owner[i] == 0 ? run + 1 : 0;
            if (run == size) {
                int start = i - size + 1;
                for (int j = start; j <= i; j++) owner[j] = mId;
                return start;
            }
        }
        return -1;
    }

    public int freeMemory(int mId) {
        int freed = 0;
        for (int i = 0; i < owner.length; i++)
            if (owner[i] == mId) {
                owner[i] = 0;
                freed++;
            }
        return freed;
    }
}
