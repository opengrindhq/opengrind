// A binary heap of [early score, index] pairs, the highest early score on top.
class MaxHeap {
  constructor() {
    this.items = [];
  }

  get size() {
    return this.items.length;
  }

  peek() {
    return this.items[0];
  }

  push(item) {
    const items = this.items;
    let at = items.length;
    items.push(item);
    while (at > 0) {
      const parent = (at - 1) >> 1;
      if (items[parent][0] >= item[0]) break;
      items[at] = items[parent];
      at = parent;
    }
    items[at] = item;
  }

  pop() {
    const items = this.items;
    const top = items[0];
    const last = items.pop();
    if (items.length > 0) {
      let at = 0;
      while (true) {
        let child = 2 * at + 1;
        if (child >= items.length) break;
        if (child + 1 < items.length && items[child + 1][0] > items[child][0]) child++;
        if (items[child][0] <= last[0]) break;
        items[at] = items[child];
        at = child;
      }
      items[at] = last;
    }
    return top;
  }
}

function findMaxValueOfEquation(points, k) {
  let best = null;
  const early = []; // early[i] = y - x: what point i adds as the earlier point of a pair
  const heap = new MaxHeap();
  for (let j = 0; j < points.length; j++) {
    const [xj, yj] = points[j];
    early.push(yj - xj);
    const late = yj + xj; // what point j adds as the later point of a pair
    // Drop the top while it is too far away. x only grows, so it never comes back in reach.
    while (heap.size > 0 && xj - points[heap.peek()[1]][0] > k) heap.pop();
    if (heap.size > 0) {
      const i = heap.peek()[1];
      const value = early[i] + late;
      if (best === null || value > best) best = value;
    }
    heap.push([early[j], j]);
  }
  return best;
}
