function maxProbability(n, edges, succProb, startNode, endNode) {
  const graph = Array.from({ length: n }, () => []);
  edges.forEach(([a, b], i) => {
    graph[a].push([b, succProb[i]]);
    graph[b].push([a, succProb[i]]);
  });
  const best = new Array(n).fill(0);
  best[startNode] = 1;

  // A binary max-heap of [chance, node] pairs, largest chance on top.
  const heap = [];
  const push = (item) => {
    heap.push(item);
    let i = heap.length - 1;
    while (i > 0) {
      const parent = (i - 1) >> 1;
      if (heap[parent][0] >= heap[i][0]) break;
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
        let big = i;
        if (left < heap.length && heap[left][0] > heap[big][0]) big = left;
        if (right < heap.length && heap[right][0] > heap[big][0]) big = right;
        if (big === i) break;
        [heap[big], heap[i]] = [heap[i], heap[big]];
        i = big;
      }
    }
    return top;
  };

  push([1, startNode]);
  while (heap.length > 0) {
    const [chance, node] = pop();
    if (node === endNode) return chance;
    if (chance < best[node]) continue;
    for (const [neighbour, p] of graph[node]) {
      const candidate = chance * p;
      if (candidate > best[neighbour]) {
        best[neighbour] = candidate;
        push([candidate, neighbour]);
      }
    }
  }
  return 0;
}
