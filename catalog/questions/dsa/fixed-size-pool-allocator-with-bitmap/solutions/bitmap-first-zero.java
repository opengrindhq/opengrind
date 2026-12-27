class PoolAllocator {
    private int bits = 0; // bit r is 1 while row r is in use

    public int myMalloc() {
        int before = bits;
        for (int row = 0; row < 32; row++) {
            int shifted = before >>> row;
            int used = shifted & 1;
            if (used == 0) {
                int mask = 1 << row;
                int after = before | mask;
                bits = after;
                return row;
            }
        }
        return -1;
    }

    public boolean myFree(int row) {
        int before = bits;
        int shifted = before >>> row;
        int used = shifted & 1;
        if (used == 0) {
            return false;
        }
        int mask = ~(1 << row);
        int after = before & mask;
        bits = after;
        return true;
    }
}
