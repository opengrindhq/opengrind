function maxGeneticDifference(parents, queries) {
  const BITS = 18;
  const n = parents.length;
  const children = Array.from({ length: n }, () => []);
  let root = 0;
  for (let node = 0; node < n; node++) {
    if (parents[node] === -1) root = node;
    else children[parents[node]].push(node);
  }
  const asks = Array.from({ length: n }, () => []);
  queries.forEach(([node, val], qi) => asks[node].push([val, qi]));

  const size = n * BITS + 2;
  const left = new Int32Array(size);
  const right = new Int32Array(size);
  const count = new Int32Array(size);
  let freeNode = 1;
  const answers = new Array(queries.length).fill(0);
  const stack = [root];
  while (stack.length > 0) {
    const node = stack.pop();
    if (node >= 0) {
      let cur = 0;
      for (let b = BITS - 1; b >= 0; b--) {
        const one = (node >> b) & 1;
        let nxt = one ? right[cur] : left[cur];
        if (nxt === 0) {
          nxt = freeNode++;
          if (one) right[cur] = nxt;
          else left[cur] = nxt;
        }
        count[nxt]++;
        cur = nxt;
      }
      for (const [val, qi] of asks[node]) {
        cur = 0;
        let res = 0;
        for (let b = BITS - 1; b >= 0; b--) {
          const wantOne = 1 - ((val >> b) & 1);
          const child = wantOne ? right[cur] : left[cur];
          if (child !== 0 && count[child] > 0) {
            res |= 1 << b;
            cur = child;
          } else {
            cur = wantOne ? left[cur] : right[cur];
          }
        }
        answers[qi] = res;
      }
      stack.push(~node);
      for (const c of children[node]) stack.push(c);
    } else {
      const leaving = ~node;
      let cur = 0;
      for (let b = BITS - 1; b >= 0; b--) {
        cur = (leaving >> b) & 1 ? right[cur] : left[cur];
        count[cur]--;
      }
    }
  }
  return answers;
}
