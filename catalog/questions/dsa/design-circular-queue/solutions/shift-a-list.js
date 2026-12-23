class MyCircularQueue {
  constructor(k) {
    this.size = k;
    this.items = [];
  }

  enQueue(value) {
    if (this.isFull()) return false;
    this.items.push(value);
    return true;
  }

  deQueue() {
    if (this.isEmpty()) return false;
    this.items.shift(); // every other item moves one place left
    return true;
  }

  front() {
    return this.isEmpty() ? -1 : this.items[0];
  }

  rear() {
    return this.isEmpty() ? -1 : this.items[this.items.length - 1];
  }

  isEmpty() {
    return this.items.length === 0;
  }

  isFull() {
    return this.items.length === this.size;
  }
}
