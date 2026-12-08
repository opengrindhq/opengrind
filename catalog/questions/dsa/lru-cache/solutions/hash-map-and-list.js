class CacheNode {
    constructor(key, value) {
        this.key = key;
        this.value = value;
        this.prev = null;
        this.next = null;
    }
}

class LRUCache {
    /**
     * @param {number} capacity
     */
    constructor(capacity) {
        this.capacity = capacity;
        this.nodes = new Map();  // key -> node
        // Sentinels: head.next is the most recent node; tail.prev is the least recent.
        this.head = new CacheNode(0, 0);
        this.tail = new CacheNode(0, 0);
        this.head.next = this.tail;
        this.tail.prev = this.head;
    }

    unlink(node) {
        node.prev.next = node.next;
        node.next.prev = node.prev;
    }

    pushFront(node) {
        node.prev = this.head;
        node.next = this.head.next;
        this.head.next.prev = node;
        this.head.next = node;
    }

    /**
     * @param {number} key
     * @return {number}
     */
    get(key) {
        const node = this.nodes.get(key);
        if (node === undefined) return -1;
        this.unlink(node);
        this.pushFront(node);
        return node.value;
    }

    /**
     * @param {number} key
     * @param {number} value
     * @return {void}
     */
    put(key, value) {
        const node = this.nodes.get(key);
        if (node !== undefined) {
            node.value = value;
            this.unlink(node);
            this.pushFront(node);
            return;
        }
        if (this.nodes.size === this.capacity) {
            const oldest = this.tail.prev;
            this.unlink(oldest);
            this.nodes.delete(oldest.key);
        }
        const fresh = new CacheNode(key, value);
        this.nodes.set(key, fresh);
        this.pushFront(fresh);
    }
}
