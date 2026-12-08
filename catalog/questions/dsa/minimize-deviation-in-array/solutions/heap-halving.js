function minimumDeviation(nums) {
  // A max-heap kept in a plain array.
  const heap = [];
  const push = (v) => {
    heap.push(v);
    let i = heap.length - 1;
    while (i > 0) {
      const parent = (i - 1) >> 1;
      if (heap[parent] >= heap[i]) break;
      [heap[parent], heap[i]] = [heap[i], heap[parent]];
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
        const left = 2 * i + 1, right = left + 1;
        let big = i;
        if (left < heap.length && heap[left] > heap[big]) big = left;
        if (right < heap.length && heap[right] > heap[big]) big = right;
        if (big === i) break;
        [heap[big], heap[i]] = [heap[i], heap[big]];
        i = big;
      }
    }
    return top;
  };

  // Double every odd value once. From here on, values can only go down.
  let low = Infinity;
  for (const x of nums) {
    const v = x % 2 ? x * 2 : x;
    push(v);
    low = Math.min(low, v);
  }
  let best = Infinity;
  for (;;) {
    const top = pop();
    best = Math.min(best, top - low);
    if (top % 2) break;
    push(top / 2);
    low = Math.min(low, top / 2);
  }
  return best;
}
