class MyHashMap {
    constructor() {
        // Each pair is [key, value].
        this.pairs = [];
    }

    put(key, value) {
        for (let i = 0; i < this.pairs.length; i++) {
            const pair = this.pairs[i];
            if (pair[0] === key) {
                pair[1] = value;
                return;
            }
        }
        const added = [key, value];
        this.pairs.push(added);
    }

    get(key) {
        for (let i = 0; i < this.pairs.length; i++) {
            const pair = this.pairs[i];
            if (pair[0] === key) return pair[1];
        }
        return -1;
    }

    remove(key) {
        for (let i = 0; i < this.pairs.length; i++) {
            const pair = this.pairs[i];
            if (pair[0] === key) {
                this.pairs.splice(i, 1);
                return;
            }
        }
    }
}
