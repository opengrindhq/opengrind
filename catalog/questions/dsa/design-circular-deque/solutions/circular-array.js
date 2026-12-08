class MyCircularDeque {
    constructor(k) {
        this.k = k;
        this.slots = new Array(k).fill(0);
        this.head = 0;  // slot of the front item
        this.size = 0;
    }

    insertFront(value) {
        if (this.isFull()) return false;
        this.head = (this.head - 1 + this.k) % this.k;
        this.slots[this.head] = value;
        this.size++;
        return true;
    }

    insertLast(value) {
        if (this.isFull()) return false;
        this.slots[(this.head + this.size) % this.k] = value;
        this.size++;
        return true;
    }

    deleteFront() {
        if (this.isEmpty()) return false;
        this.head = (this.head + 1) % this.k;
        this.size--;
        return true;
    }

    deleteLast() {
        if (this.isEmpty()) return false;
        this.size--;
        return true;
    }

    getFront() {
        return this.isEmpty() ? -1 : this.slots[this.head];
    }

    getRear() {
        return this.isEmpty() ? -1 : this.slots[(this.head + this.size - 1) % this.k];
    }

    isEmpty() {
        return this.size === 0;
    }

    isFull() {
        return this.size === this.k;
    }
}
