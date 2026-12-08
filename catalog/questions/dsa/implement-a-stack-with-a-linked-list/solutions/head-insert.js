class LinkedStack {
  constructor() {
    this.head = null;
    this.count = 0;
  }

  push(val) {
    this.head = new ListNode(val, this.head);
    this.count++;
  }

  pop() {
    if (this.head) {
      this.head = this.head.next;
      this.count--;
    }
  }

  top() {
    return this.head ? this.head.val : -1;
  }

  size() {
    return this.count;
  }

  isEmpty() {
    return this.head === null;
  }
}
