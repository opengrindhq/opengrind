class MyQueue {
    constructor() {
        this.head = null;
        this.tail = null;
    }

    push(x) {
        const node = { val: x, next: null };
        if (this.tail === null) {
            this.head = node;
            this.tail = node;
        } else {
            this.tail.next = node;
            this.tail = node;
        }
    }

    pop() {
        if (this.head === null) return -1;
        const node = this.head;
        this.head = node.next;
        if (this.head === null) this.tail = null;
        return node.val;
    }
}
