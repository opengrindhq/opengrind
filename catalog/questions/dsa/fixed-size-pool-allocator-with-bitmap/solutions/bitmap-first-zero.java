class PoolAllocator {
    private int bits = 0;

    public int myMalloc() {
        for (int row = 0; row < 32; row++) {
            if (((bits >>> row) & 1) == 0) {
                bits |= 1 << row;
                return row;
            }
        }
        return -1;
    }

    public boolean myFree(int row) {
        if (((bits >>> row) & 1) == 0) {
            return false;
        }
        bits &= ~(1 << row);
        return true;
    }
}
