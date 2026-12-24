class MapSum {
    constructor() {
        // Each node holds its children by letter, and the sum of every value stored at or below it.
        this.root = { next: new Map(), total: 0 };
        this.values = new Map();  // the value each full key holds right now
    }

    insert(key, val) {
        const old = this.values.get(key) ?? 0;
        const change = val - old;  // an overwrite adds only the difference
        this.values.set(key, val);
        let node = this.root;
        node.total += change;  // the root is on every key's path
        for (const ch of key) {
            if (!node.next.has(ch)) node.next.set(ch, { next: new Map(), total: 0 });
            node = node.next.get(ch);
            const before = node.total;
            const total = before + change;
            node.total = total;
        }
    }

    sum(prefix) {
        let node = this.root;
        for (const ch of prefix) {
            if (!node.next.has(ch)) return 0;  // no key goes this way
            node = node.next.get(ch);
        }
        return node.total;
    }
}
