class MyHashMap {
    constructor() {
        // The index is the key; -1 marks a key with no value.
        const missing = -1;
        this._values = new Array(1000001).fill(missing);
    }

    put(key, value) {
        this._values[key] = value;
    }

    get(key) {
        const value = this._values[key];
        return value;
    }

    remove(key) {
        const missing = -1;
        this._values[key] = missing;
    }
}
