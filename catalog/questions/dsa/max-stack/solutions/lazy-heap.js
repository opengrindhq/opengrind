class MaxStack {
  constructor() {
    this.values = [];
    this.gone = [];
    this.order = []; // ids in push order
    this.heap = []; // binary heap of [value, id]: largest value first, then the newer id
  }

  before(a, b) {
    return a[0] > b[0] || (a[0] === b[0] && a[1] > b[1]);
  }

  heapPush(item) {
    const h = this.heap;
    h.push(item);
    let i = h.length - 1;
    while (i > 0) {
      const parent = (i - 1) >> 1;
      if (!this.before(h[i], h[parent])) break;
      [h[i], h[parent]] = [h[parent], h[i]];
      i = parent;
    }
  }

  heapPop() {
    const h = this.heap;
    const top = h[0];
    const last = h.pop();
    if (h.length > 0) {
      h[0] = last;
      let i = 0;
      for (;;) {
        const l = 2 * i + 1;
        const r = l + 1;
        let best = i;
        if (l < h.length && this.before(h[l], h[best])) best = l;
        if (r < h.length && this.before(h[r], h[best])) best = r;
        if (best === i) break;
        [h[i], h[best]] = [h[best], h[i]];
        i = best;
      }
    }
    return top;
  }

  push(x) {
    const i = this.values.length;
    this.values.push(x);
    this.gone.push(false);
    this.order.push(i);
    this.heapPush([x, i]);
  }

  trimTop() {
    while (this.gone[this.order[this.order.length - 1]]) this.order.pop();
  }

  trimHeap() {
    while (this.gone[this.heap[0][1]]) this.heapPop();
  }

  pop() {
    this.trimTop();
    const i = this.order.pop();
    this.gone[i] = true;
    return this.values[i];
  }

  top() {
    this.trimTop();
    return this.values[this.order[this.order.length - 1]];
  }

  peekMax() {
    this.trimHeap();
    return this.values[this.heap[0][1]];
  }

  popMax() {
    this.trimHeap();
    const i = this.heapPop()[1];
    this.gone[i] = true;
    return this.values[i];
  }
}
