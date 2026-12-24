class MyLinkedList {
    constructor() {
        this.head = { val: 0, next: null };  // placeholder in front of the first value
        this.size = 0;
    }

    get(index) {
        if (index < 0 || index >= this.size) return -1;
        let node = this.head.next;
        for (let i = 0; i < index; i++) node = node.next;
        return node.val;
    }

    addAtHead(val) {
        this.head.next = { val, next: this.head.next };
        this.size++;
    }

    addAtTail(val) {
        let prev = this.head;
        while (prev.next !== null) prev = prev.next;
        prev.next = { val, next: null };
        this.size++;
    }

    addAtIndex(index, val) {
        if (index > this.size) return;
        let prev = this.head;
        for (let i = 0; i < index; i++) prev = prev.next;
        prev.next = { val, next: prev.next };
        this.size++;
    }

    deleteAtIndex(index) {
        if (index < 0 || index >= this.size) return;
        let prev = this.head;
        for (let i = 0; i < index; i++) prev = prev.next;
        prev.next = prev.next.next;
        this.size--;
    }
}
