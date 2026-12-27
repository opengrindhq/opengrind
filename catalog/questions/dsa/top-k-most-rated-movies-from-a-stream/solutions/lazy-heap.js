// JavaScript has no built-in heap, so this keeps a small binary heap, best entry first.
class MinHeap {
  constructor(less) {
    this.items = [];
    this.less = less;
  }

  get size() {
    return this.items.length;
  }

  peek() {
    return this.items[0];
  }

  push(item) {
    const a = this.items;
    a.push(item);
    let i = a.length - 1;
    while (i > 0) {
      const parent = (i - 1) >> 1;
      if (!this.less(a[i], a[parent])) break;
      [a[i], a[parent]] = [a[parent], a[i]];
      i = parent;
    }
  }

  pop() {
    const a = this.items;
    const top = a[0];
    const last = a.pop();
    if (a.length > 0) {
      a[0] = last;
      let i = 0;
      for (;;) {
        const left = 2 * i + 1;
        const right = left + 1;
        let m = i;
        if (left < a.length && this.less(a[left], a[m])) m = left;
        if (right < a.length && this.less(a[right], a[m])) m = right;
        if (m === i) break;
        [a[i], a[m]] = [a[m], a[i]];
        i = m;
      }
    }
    return top;
  }
}

// The better entry goes first: higher count, then the smaller name.
function ratingBefore(x, y) {
  if (x.count !== y.count) return x.count > y.count;
  return x.movie < y.movie;
}

class TopMovies {
  constructor(k) {
    this.k = k;
    // movie -> its number of ratings now, always up to date
    this.counts = new Map();
    // One entry for every rating, best entry in front. Some are out of date.
    this.heap = new MinHeap(ratingBefore);
  }

  rate(movie) {
    const count = (this.counts.get(movie) || 0) + 1;
    this.counts.set(movie, count);
    this.heap.push({ count, movie });
  }

  top() {
    const kept = [];
    while (this.heap.size > 0 && kept.length < this.k) {
      const entry = this.heap.peek();
      const stored = entry.count;
      const now = this.counts.get(entry.movie);
      this.heap.pop();
      // An entry is up to date only if it holds the movie's count now.
      if (stored === now) kept.push(entry);
    }
    // The kept entries are still good, so they go back for the next call.
    for (const entry of kept) this.heap.push(entry);
    return kept.map((entry) => entry.movie);
  }
}
