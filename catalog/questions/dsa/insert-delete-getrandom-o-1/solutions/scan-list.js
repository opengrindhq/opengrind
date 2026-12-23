class RandomizedSet {
    constructor() {
        this.vals = [];
    }

    insert(val) {
        if (this.vals.includes(val)) return false;
        this.vals.push(val);
        return true;
    }

    remove(val) {
        const i = this.vals.indexOf(val);
        if (i < 0) return false;
        this.vals.splice(i, 1);  // every value after it shifts one place left
        return true;
    }

    getRandom() {
        const pick = Math.floor(Math.random() * this.vals.length);
        return this.vals[pick];
    }
}
