class PoolAllocator {
    constructor() {
        this.bits = 0; // bit r is 1 while row r is in use
    }

    myMalloc() {
        const before = this.bits;
        for (let row = 0; row < 32; row++) {
            const shifted = before >>> row;
            const used = shifted & 1;
            if (used === 0) {
                const mask = 1 << row;
                const after = before | mask;
                this.bits = after;
                return row;
            }
        }
        return -1;
    }

    myFree(row) {
        const before = this.bits;
        const shifted = before >>> row;
        const used = shifted & 1;
        if (used === 0) {
            return false;
        }
        const mask = ~(1 << row);
        const after = before & mask;
        this.bits = after;
        return true;
    }
}
