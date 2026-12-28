function bestSpread(n, edges, price) {
  const adj = Array.from({ length: n }, () => []);
  for (const [a, b] of edges) {
    adj[a].push(b);
    adj[b].push(a);
  }

  // Walk the tree from node 0 with a list, so no recursion is needed. Parents come before children.
  const parent = new Array(n).fill(-1);
  const seen = new Array(n).fill(false);
  seen[0] = true;
  const order = [0];
  for (let i = 0; i < order.length; i++) {
    const node = order[i];
    for (const near of adj[node]) {
      if (!seen[near]) {
        seen[near] = true;
        parent[near] = node;
        order.push(near);
      }
    }
  }

  // down[v]: the best path that starts at v and stays in its subtree, v's price included.
  // top1[v] and top2[v]: the two best downs among v's children. 0 means there is none.
  const down = new Array(n).fill(0);
  const top1 = new Array(n).fill(0);
  const top2 = new Array(n).fill(0);
  const top1Child = new Array(n).fill(-1);
  for (let i = n - 1; i >= 0; i--) {
    const v = order[i];
    down[v] = price[v] + top1[v];
    const p = parent[v];
    if (p >= 0) {
      if (down[v] > top1[p]) {
        top2[p] = top1[p];
        top1[p] = down[v];
        top1Child[p] = v;
      } else if (down[v] > top2[p]) {
        top2[p] = down[v];
      }
    }
  }

  // up[c]: the best path that starts at c's parent u and never enters c's subtree.
  const up = new Array(n).fill(0);
  let best = 0;
  for (const u of order) {
    for (const c of adj[u]) {
      if (c === parent[u]) continue;
      const other = top1Child[u] === c ? top2[u] : top1[u];
      const longer = Math.max(up[u], other);
      up[c] = price[u] + longer;
      best = Math.max(best, down[c], up[c]);
    }
  }
  return best;
}
