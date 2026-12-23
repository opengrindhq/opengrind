class RandomizedCollection {
    constructor() {
        this.vals = [];  // every copy, in one list
    }

    insert(val) {
        let fresh = true;
        for (let i = 0; i < this.vals.length; i++) {
            if (this.vals[i] === val) {
                fresh = false;
                break;
            }
        }
        this.vals.push(val);
        return fresh;
    }

    remove(val) {
        for (let i = 0; i < this.vals.length; i++) {
            if (this.vals[i] === val) {
                this.vals.splice(i, 1);  // every copy after it shifts back one place
                return true;
            }
        }
        return false;
    }

    getRandom() {
        const pick = Math.floor(Math.random() * this.vals.length);
        return this.vals[pick];
    }
}
