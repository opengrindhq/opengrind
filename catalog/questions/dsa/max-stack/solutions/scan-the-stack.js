class MaxStack {
  constructor() {
    this.items = [];
  }

  push(x) {
    this.items.push(x);
  }

  pop() {
    return this.items.pop();
  }

  top() {
    return this.items[this.items.length - 1];
  }

  largest() {
    let best = this.items[0];
    for (const x of this.items) if (x > best) best = x;
    return best;
  }

  peekMax() {
    return this.largest();
  }

  popMax() {
    const best = this.largest();
    let at = this.items.length - 1;
    while (this.items[at] !== best) at--; // from the top down, so the copy nearest the top is found first
    return this.items.splice(at, 1)[0];
  }
}
