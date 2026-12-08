class MyHashMap {
    constructor() {
        // The index is the key; -1 marks a key with no value.
        this.values = new Array(1000001).fill(-1);
    }

    put(key, value) {
        this.values[key] = value;
    }

    get(key) {
        return this.values[key];
    }

    remove(key) {
        this.values[key] = -1;
    }
}
