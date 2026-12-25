class OrderedStream {
    /**
     * @param {number} n
     */
    constructor(n) {
        this.n = n;
        this.stored = new Map();
        this.returned = 0;  // ids 1 through returned have already gone out
    }

    /**
     * @param {number} idKey
     * @param {string} value
     * @return {string[]}
     */
    insert(idKey, value) {
        this.stored.set(idKey, value);
        const ready = [];
        let nextId = this.returned + 1;
        // Sort every stored pair again on each insert, then walk the ids from the front.
        const inOrder = [...this.stored].sort((a, b) => a[0] - b[0]);
        for (const [key, val] of inOrder) {
            if (key === nextId) {
                ready.push(val);
                nextId++;
            } else if (key > nextId) {
                break;
            }
        }
        this.returned = nextId - 1;
        return ready;
    }
}
