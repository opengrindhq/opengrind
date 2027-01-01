function countVisitedNodes(edges) {
  const n = edges.length;
  const answer = new Array(n).fill(0);
  const state = new Array(n).fill(0); // 0 unseen, 1 on the current walk, 2 finished
  for (let start = 0; start < n; start++) {
    if (state[start] !== 0) continue;
    const path = [];
    let node = start;
    while (state[node] === 0) {
      state[node] = 1;
      path.push(node);
      node = edges[node];
    }
    let end = path.length;
    if (state[node] === 1) {
      const idx = path.indexOf(node);
      const loop = path.length - idx;
      for (let k = idx; k < path.length; k++) {
        answer[path[k]] = loop;
        state[path[k]] = 2;
      }
      end = idx;
    }
    for (let k = end - 1; k >= 0; k--) {
      const v = path[k];
      const after = edges[v];
      answer[v] = answer[after] + 1;
      state[v] = 2;
    }
  }
  return answer;
}
