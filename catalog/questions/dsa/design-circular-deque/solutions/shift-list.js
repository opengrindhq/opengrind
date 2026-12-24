class MyCircularDeque {
    constructor(k) {
        this.k = k;
        this.items = [];  // front first
    }

    insertFront(value) {
        if (this.isFull()) return false;
        this.items.unshift(value);  // every other item moves one place right
        return true;
    }

    insertLast(value) {
        if (this.isFull()) return false;
        this.items.push(value);
        return true;
    }

    deleteFront() {
        if (this.isEmpty()) return false;
        this.items.shift();  // every other item moves one place left
        return true;
    }

    deleteLast() {
        if (this.isEmpty()) return false;
        this.items.pop();
        return true;
    }

    getFront() {
        return this.isEmpty() ? -1 : this.items[0];
    }

    getRear() {
        return this.isEmpty() ? -1 : this.items[this.items.length - 1];
    }

    isEmpty() {
        return this.items.length === 0;
    }

    isFull() {
        return this.items.length === this.k;
    }
}
