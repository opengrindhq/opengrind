class MapSum {
    constructor() {
        this.items = new Map();
    }

    insert(key, val) {
        this.items.set(key, val);
    }

    sum(prefix) {
        let total = 0;
        for (const [key, val] of this.items) {
            if (key.startsWith(prefix)) {
                total += val;
            }
        }
        return total;
    }
}
