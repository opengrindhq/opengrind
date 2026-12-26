class LinkedStack {
  constructor() {
    this.head = null;
  }

  push(val) {
    const node = new ListNode(val, null);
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
    if (this.head === null) {
      return;
    }
    if (this.head.next === null) {
      this.head = null;
      return;
    }
    let before = this.head;
    while (before.next.next !== null) {
      before = before.next;
    }
    before.next = null;
  }

  top() {
    if (this.head === null) {
      return -1;
    }
    let last = this.head;
    while (last.next !== null) {
      last = last.next;
    }
    return last.val;
  }

  size() {
    let count = 0;
    let node = this.head;
    while (node !== null) {
      count++;
      node = node.next;
    }
    return count;
  }

  isEmpty() {
    return this.head === null;
  }
}
