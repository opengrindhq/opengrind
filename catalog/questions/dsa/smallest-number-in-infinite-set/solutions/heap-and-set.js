// JavaScript has no built-in heap, so this keeps a small binary min-heap in an array.
class SmallestInfiniteSet {
  constructor() {
    this.nextFree = 1;        // smallest number never taken out of the infinite set
    this.back = [];           // numbers put back and not yet taken out, smallest on top
    this.inBack = new Set();  // the same numbers, for a quick duplicate check
  }

  popSmallest() {
    if (this.back.length > 0) {
      const num = this.heapPop();
      this.inBack.delete(num);
      return num;
    }
    return this.nextFree++;
  }

  addBack(num) {
    if (num < this.nextFree && !this.inBack.has(num)) {
      this.heapPush(num);
      this.inBack.add(num);
    }
  }

  heapPush(val) {
    const h = this.back;
    h.push(val);
    let i = h.length - 1;
    while (i > 0) {
      const parent = (i - 1) >> 1;
      if (h[parent] <= h[i]) break;
      [h[parent], h[i]] = [h[i], h[parent]];
      i = parent;
    }
  }

  heapPop() {
    const h = this.back;
    const top = h[0];
    const last = h.pop();
    if (h.length > 0) {
      h[0] = last;
      let i = 0;
      for (;;) {
        const l = 2 * i + 1, r = l + 1;
        let smallest = i;
        if (l < h.length && h[l] < h[smallest]) smallest = l;
        if (r < h.length && h[r] < h[smallest]) smallest = r;
        if (smallest === i) break;
        [h[smallest], h[i]] = [h[i], h[smallest]];
        i = smallest;
      }
    }
    return top;
  }
}
