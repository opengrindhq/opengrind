class PoolAllocator {
public:
    PoolAllocator() : bits(0) {}

    int myMalloc() {
        for (int row = 0; row < 32; row++) {
            if (((bits >> row) & 1u) == 0) {
                bits |= 1u << row;
                return row;
            }
        }
        return -1;
    }

    bool myFree(int row) {
        if (((bits >> row) & 1u) == 0) {
            return false;
        }
        bits &= ~(1u << row);
        return true;
    }

private:
    unsigned int bits;
};
