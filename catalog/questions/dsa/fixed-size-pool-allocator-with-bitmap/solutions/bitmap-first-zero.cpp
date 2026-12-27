class PoolAllocator {
public:
    PoolAllocator() : bits(0) {}

    int myMalloc() {
        unsigned int before = bits;
        for (int row = 0; row < 32; row++) {
            unsigned int shifted = before >> row;
            unsigned int used = shifted & 1u;
            if (used == 0) {
                unsigned int mask = 1u << row;
                unsigned int after = before | mask;
                bits = after;
                return row;
            }
        }
        return -1;
    }

    bool myFree(int row) {
        unsigned int before = bits;
        unsigned int shifted = before >> row;
        unsigned int used = shifted & 1u;
        if (used == 0) {
            return false;
        }
        unsigned int mask = ~(1u << row);
        unsigned int after = before & mask;
        bits = after;
        return true;
    }

private:
    unsigned int bits; // bit r is 1 while row r is in use
};
