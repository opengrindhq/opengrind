function getOrder(tasks) {
  const n = tasks.length;
  const byRelease = [...Array(n).keys()].sort((a, b) => tasks[a][0] - tasks[b][0]);

  // Binary min-heap of [duration, number]: shortest first, lowest number on a tie.
  const heap = [];
  const less = (a, b) => (a[0] !== b[0] ? a[0] < b[0] : a[1] < b[1]);
  const push = (item) => {
    heap.push(item);
    let i = heap.length - 1;
    while (i > 0) {
      const parent = (i - 1) >> 1;
      if (!less(heap[i], heap[parent])) break;
      [heap[i], heap[parent]] = [heap[parent], heap[i]];
      i = parent;
    }
  };
  const pop = () => {
    const top = heap[0];
    const last = heap.pop();
    if (heap.length > 0) {
      heap[0] = last;
      let i = 0;
      for (;;) {
        const left = 2 * i + 1;
        const right = left + 1;
        let best = i;
        if (left < heap.length && less(heap[left], heap[best])) best = left;
        if (right < heap.length && less(heap[right], heap[best])) best = right;
        if (best === i) break;
        [heap[i], heap[best]] = [heap[best], heap[i]];
        i = best;
      }
    }
    return top;
  };

  const result = [];
  let clock = 0;
  let pos = 0;
  while (pos < n || heap.length > 0) {
    if (heap.length === 0 && tasks[byRelease[pos]][0] > clock) clock = tasks[byRelease[pos]][0];
    while (pos < n && tasks[byRelease[pos]][0] <= clock) {
      const i = byRelease[pos++];
      push([tasks[i][1], i]);
    }
    const [duration, i] = pop();
    result.push(i);
    clock += duration;
  }
  return result;
}
