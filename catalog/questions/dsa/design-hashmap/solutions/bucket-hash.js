const BUCKETS = 1000;

class MyHashMap {
    constructor() {
        // Each bucket is a list of [key, value] pairs.
        this._buckets = Array.from({ length: BUCKETS }, () => []);
    }

    put(key, value) {
        const place = key % BUCKETS;
        const bucket = this._buckets[place];
        for (let i = 0; i < bucket.length; i++) {
            const pair = bucket[i];
            if (pair[0] === key) {
                pair[1] = value;
                return;
            }
        }
        const added = [key, value];
        bucket.push(added);
    }

    get(key) {
        const place = key % BUCKETS;
        const bucket = this._buckets[place];
        for (let i = 0; i < bucket.length; i++) {
            const pair = bucket[i];
            if (pair[0] === key) return pair[1];
        }
        return -1;
    }

    remove(key) {
        const place = key % BUCKETS;
        const bucket = this._buckets[place];
        for (let i = 0; i < bucket.length; i++) {
            const pair = bucket[i];
            if (pair[0] === key) {
                bucket.splice(i, 1);
                return;
            }
        }
    }
}
