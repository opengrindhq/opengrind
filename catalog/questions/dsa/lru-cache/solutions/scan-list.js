class LRUCache {
    /**
     * @param {number} capacity
     */
    constructor(capacity) {
        this.capacity = capacity;
        this.pairs = [];  // [key, value], least recent first
    }

    /**
     * @param {number} key
     * @return {number}
     */
    get(key) {
        for (let i = 0; i < this.pairs.length; i++) {
            const [k, v] = this.pairs[i];
            if (k === key) {
                this.pairs.splice(i, 1);
                this.pairs.push([k, v]);
                return v;
            }
        }
        return -1;
    }

    /**
     * @param {number} key
     * @param {number} value
     * @return {void}
     */
    put(key, value) {
        let found = false;
        for (let i = 0; i < this.pairs.length; i++) {
            if (this.pairs[i][0] === key) {
                this.pairs.splice(i, 1);
                found = true;
                break;
            }
        }
        if (!found && this.pairs.length === this.capacity) {
            const oldest = this.pairs.shift();
        }
        this.pairs.push([key, value]);
    }
}
