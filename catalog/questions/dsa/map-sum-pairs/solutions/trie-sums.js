class MapSum {
    constructor() {
        // Each node holds its children by letter, and the sum of every value stored at or below it.
        this.root = { next: new Map(), total: 0 };
        this.values = new Map();  // the value each full key holds right now
    }

    insert(key, val) {
        const delta = val - (this.values.get(key) ?? 0);
        this.values.set(key, val);
        let node = this.root;
        node.total += delta;
        for (const ch of key) {
            if (!node.next.has(ch)) node.next.set(ch, { next: new Map(), total: 0 });
            node = node.next.get(ch);
            node.total += delta;
        }
    }

    sum(prefix) {
        let node = this.root;
        for (const ch of prefix) {
            node = node.next.get(ch);
            if (node === undefined) return 0;
        }
        return node.total;
    }
}
