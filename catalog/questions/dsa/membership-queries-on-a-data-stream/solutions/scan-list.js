class StreamSet {
    constructor() {
        this.items = [];
    }

    add(value) {
        this.items.push(value);
    }

    contains(value) {
        for (const item of this.items) {
            if (item === value) return true;
        }
        return false;
    }
}
