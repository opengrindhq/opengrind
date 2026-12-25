function maxKelements(nums, k) {
  // A binary max-heap stored in an array: the largest value is always at index 0.
  const heap = [];
  const push = (value) => {
    heap.push(value);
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
        const left = 2 * i + 1;
        const right = left + 1;
        let larger = i;
        if (left < heap.length && heap[left] > heap[larger]) larger = left;
        if (right < heap.length && heap[right] > heap[larger]) larger = right;
        if (larger === i) break;
        [heap[larger], heap[i]] = [heap[i], heap[larger]];
        i = larger;
      }
    }
    return top;
  };

  for (const x of nums) push(x);
  let score = 0;
  for (let move = 0; move < k; move++) {
    const largest = pop();
    score += largest;
    const reduced = Math.floor((largest + 2) / 3); // a third, rounded up
    push(reduced);
  }
  return score;
}
