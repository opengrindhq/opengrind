function maxPerformance(n, speed, efficiency, k) {
  const workers = [];
  for (let i = 0; i < n; i++) {
    workers.push([efficiency[i], speed[i]]);
  }
  workers.sort((a, b) => b[0] - a[0]);

  const heap = [];
  function heapPush(val) {
    heap.push(val);
    let i = heap.length - 1;
    while (i > 0) {
      const p = (i - 1) >> 1;
      if (heap[p] <= heap[i]) break;
      [heap[p], heap[i]] = [heap[i], heap[p]];
      i = p;
    }
  }
  function heapPop() {
    const top = heap[0];
    const bottom = heap.pop();
    if (heap.length > 0) {
      heap[0] = bottom;
      let i = 0;
      while (true) {
        const left = (i << 1) + 1;
        const right = left + 1;
        let smallest = i;
        if (left < heap.length && heap[left] < heap[smallest]) smallest = left;
        if (right < heap.length && heap[right] < heap[smallest]) smallest = right;
        if (smallest === i) break;
        [heap[i], heap[smallest]] = [heap[smallest], heap[i]];
        i = smallest;
      }
    }
    return top;
  }

  let speedSum = 0n;
  let best = 0n;

  for (const [eff, spd] of workers) {
    heapPush(spd);
    speedSum += BigInt(spd);
    if (heap.length > k) {
      // The slowest leaves. k others at least as fast are held, and they stay allowed.
      const dropped = heapPop();
      speedSum -= BigInt(dropped);
    }
    // Everyone held has an efficiency of at least eff.
    const performance = speedSum * BigInt(eff);
    if (performance > best) {
      best = performance;
    }
  }

  return Number(best % 1000000007n);
}
