class PoolAllocator {
    constructor() {
        this.bits = 0;
    }

    myMalloc() {
        for (let row = 0; row < 32; row++) {
            if (((this.bits >>> row) & 1) === 0) {
                this.bits |= 1 << row;
                return row;
            }
        }
        return -1;
    }

    myFree(row) {
        if (((this.bits >>> row) & 1) === 0) {
            return false;
        }
        this.bits &= ~(1 << row);
        return true;
    }
}
