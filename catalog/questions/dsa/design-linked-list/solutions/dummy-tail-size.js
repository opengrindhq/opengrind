class MyLinkedList {
    constructor() {
        this.head = { val: 0, next: null };  // placeholder in front of the first value
        this.tail = this.head;
        this.size = 0;
    }

    get(index) {
        if (index < 0 || index >= this.size) return -1;
        let node = this.head.next;
        for (let i = 0; i < index; i++) node = node.next;
        return node.val;
    }

    addAtHead(val) {
        this.addAtIndex(0, val);
    }

    addAtTail(val) {
        const node = { val, next: null };
        this.tail.next = node;
        this.tail = node;
        this.size++;
    }

    addAtIndex(index, val) {
        if (index > this.size) return;
        if (index === this.size) {
            this.addAtTail(val);
            return;
        }
        let prev = this.head;
        for (let i = 0; i < index; i++) prev = prev.next;
        const added = { val, next: prev.next };  // its own link first
        prev.next = added;
        this.size++;
    }

    deleteAtIndex(index) {
        if (index < 0 || index >= this.size) return;
        let prev = this.head;
        for (let i = 0; i < index; i++) prev = prev.next;
        const gone = prev.next;
        prev.next = gone.next;
        if (index === this.size - 1) this.tail = prev;
        this.size--;
    }
}
