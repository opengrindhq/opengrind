class OrderedStream {
    /**
     * @param {number} n
     */
    constructor(n) {
        this.n = n;
        this.nextId = 1;
        this.slots = new Array(n + 1).fill(null);  // slots[id] holds that id's value once it arrives
    }

    /**
     * @param {number} idKey
     * @param {string} value
     * @return {string[]}
     */
    insert(idKey, value) {
        this.slots[idKey] = value;
        const chunk = [];
        while (this.nextId <= this.n && this.slots[this.nextId] !== null) {
            chunk.push(this.slots[this.nextId]);
            this.nextId++;
        }
        return chunk;
    }
}
