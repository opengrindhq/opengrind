class MinHeap {
  constructor(compare) {
    this.items = [];
    this.compare = compare;
  }

  size() {
    return this.items.length;
  }

  top() {
    return this.items[0];
  }

  push(value) {
    const a = this.items;
    a.push(value);
    let i = a.length - 1;
    while (i > 0) {
      const parent = (i - 1) >> 1;
      if (this.compare(a[i], a[parent]) >= 0) break;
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
        if (left < a.length && this.compare(a[left], a[m]) < 0) m = left;
        if (right < a.length && this.compare(a[right], a[m]) < 0) m = right;
        if (m === i) break;
        [a[i], a[m]] = [a[m], a[i]];
        i = m;
      }
    }
    return top;
  }
}

function smallestChair(times, targetFriend) {
  const order = times.map((_, i) => i);
  order.sort((a, b) => times[a][0] - times[b][0]);

  const empty = new MinHeap((x, y) => x - y);
  const seated = new MinHeap((x, y) => x[0] - y[0]);
  let nextNew = 0;
  for (const i of order) {
    const arrive = times[i][0];
    const leave = times[i][1];
    while (seated.size() > 0 && seated.top()[0] <= arrive) {
      empty.push(seated.pop()[1]);
    }
    const chair = empty.size() > 0 ? empty.pop() : nextNew++;
    if (i === targetFriend) return chair;
    seated.push([leave, chair]);
  }
  return -1;
}
