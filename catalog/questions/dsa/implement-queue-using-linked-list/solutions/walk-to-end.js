class MyQueue {
    constructor() {
        this.head = null;
    }

    push(x) {
        const node = { val: x, next: null };
        if (this.head === null) {
            this.head = node;
            return;
        }
        let last = this.head;
        while (last.next !== null) {
            last = last.next;
        }
        last.next = node;
    }

    pop() {
        if (this.head === null) return -1;
        const node = this.head;
        this.head = node.next;
        return node.val;
    }
}
