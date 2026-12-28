function eatenApples(apples, days) {
  const n = apples.length;
  // count[r]: apples in stock that rot on day r. heap holds the rot days that have stock, smallest on top.
  const count = new Array(n + 20001).fill(0);
  const heap = [];

  const push = (v) => {
    heap.push(v);
    let i = heap.length - 1;
    while (i > 0) {
      const parent = (i - 1) >> 1;
      if (heap[parent] <= heap[i]) break;
      [heap[parent], heap[i]] = [heap[i], heap[parent]];
      i = parent;
    }
  };

  const pop = () => {
    const last = heap.pop();
    if (heap.length === 0) return;
    heap[0] = last;
    let i = 0;
    for (;;) {
      const l = 2 * i + 1, r = l + 1;
      let s = i;
      if (l < heap.length && heap[l] < heap[s]) s = l;
      if (r < heap.length && heap[r] < heap[s]) s = r;
      if (s === i) break;
      [heap[s], heap[i]] = [heap[i], heap[s]];
      i = s;
    }
  };

  let eaten = 0;
  let day = 0;
  while (day < n || heap.length > 0) {
    if (day < n && apples[day] > 0) {
      const rot = day + days[day];
      if (count[rot] === 0) push(rot);
      count[rot] += apples[day];
    }
    while (heap.length > 0 && heap[0] <= day) pop();
    if (heap.length > 0) {
      const rot = heap[0];
      const left = count[rot] - 1;
      count[rot] = left;
      eaten += 1;
      if (left === 0) pop();
    }
    day += 1;
  }
  return eaten;
}
