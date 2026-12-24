class MyLinkedList {
    constructor() {
        this.items = [];
    }

    get(index) {
        return 0 <= index && index < this.items.length ? this.items[index] : -1;
    }

    addAtHead(val) {
        this.items.unshift(val);
    }

    addAtTail(val) {
        this.items.push(val);
    }

    addAtIndex(index, val) {
        if (0 <= index && index <= this.items.length) this.items.splice(index, 0, val);
    }

    deleteAtIndex(index) {
        if (0 <= index && index < this.items.length) this.items.splice(index, 1);
    }
}
