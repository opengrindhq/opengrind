class MyCircularDeque {
    constructor(k) {
        this.k = k;
        this.slots = new Array(k).fill(0);
        this.head = 0;  // slot of the front item
        this.size = 0;
    }

    insertFront(value) {
        if (this.isFull()) return false;
        const front = (this.head - 1 + this.k) % this.k;  // one slot back, wrapped before the start
        this.slots[front] = value;
        this.head = front;
        this.size++;
        return true;
    }

    insertLast(value) {
        if (this.isFull()) return false;
        const slot = (this.head + this.size) % this.k;  // just after the last item, wrapped past the end
        this.slots[slot] = value;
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
        if (this.isEmpty()) return -1;
        const back = (this.head + this.size - 1) % this.k;
        return this.slots[back];
    }

    isEmpty() {
        return this.size === 0;
    }

    isFull() {
        return this.size === this.k;
    }
}
