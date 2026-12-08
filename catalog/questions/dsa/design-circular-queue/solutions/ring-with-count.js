class MyCircularQueue {
  constructor(k) {
    this.size = k;
    this.items = new Array(k).fill(0);
    this.head = 0;
    this.count = 0;
  }

  enQueue(value) {
    if (this.isFull()) return false;
    this.items[(this.head + this.count) % this.size] = value;
    this.count++;
    return true;
  }

  deQueue() {
    if (this.isEmpty()) return false;
    this.head = (this.head + 1) % this.size;
    this.count--;
    return true;
  }

  front() {
    return this.isEmpty() ? -1 : this.items[this.head];
  }

  rear() {
    return this.isEmpty() ? -1 : this.items[(this.head + this.count - 1) % this.size];
  }

  isEmpty() {
    return this.count === 0;
  }

  isFull() {
    return this.count === this.size;
  }
}
