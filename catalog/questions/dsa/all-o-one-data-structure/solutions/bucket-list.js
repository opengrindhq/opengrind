class Bucket {
    constructor(count) {
        this.count = count;
        this.keys = new Set();
        this.prev = null;
        this.next = null;
    }
}

// Buckets run in ascending count order, between two sentinels.
class AllOne {
    constructor() {
        this.head = new Bucket(0);
        this.tail = new Bucket(-1);
        this.head.next = this.tail;
        this.tail.prev = this.head;
        this.where = new Map();  // key -> the bucket holding it
    }

    linkAfter(prev, count) {
        const node = new Bucket(count);
        node.prev = prev;
        node.next = prev.next;
        prev.next.prev = node;
        prev.next = node;
        return node;
    }

    unlink(node) {
        node.prev.next = node.next;
        node.next.prev = node.prev;
    }

    inc(key) {
        const node = this.where.get(key) ?? this.head;
        let target = node.next;
        if (target.count !== node.count + 1) {
            target = this.linkAfter(node, node.count + 1);
        }
        target.keys.add(key);
        this.where.set(key, target);
        if (node !== this.head) {
            node.keys.delete(key);
            if (node.keys.size === 0) this.unlink(node);
        }
    }

    dec(key) {
        const node = this.where.get(key);
        if (node.count === 1) {
            this.where.delete(key);
        } else {
            let target = node.prev;
            if (target.count !== node.count - 1) {
                target = this.linkAfter(target, node.count - 1);
            }
            target.keys.add(key);
            this.where.set(key, target);
        }
        node.keys.delete(key);
        if (node.keys.size === 0) this.unlink(node);
    }

    getMaxKey() {
        const node = this.tail.prev;
        return node === this.head ? "" : node.keys.values().next().value;
    }

    getMinKey() {
        const node = this.head.next;
        return node === this.tail ? "" : node.keys.values().next().value;
    }
}
