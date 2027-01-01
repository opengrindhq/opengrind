function rootCount(edges, guesses, k) {
  const n = edges.length + 1;
  const adj = Array.from({ length: n }, () => []);
  for (const [a, b] of edges) {
    adj[a].push(b);
    adj[b].push(a);
  }
  let answer = 0;
  for (let root = 0; root < n; root++) {
    // Walk outward from this root: whoever finds a node is its parent.
    const parent = new Array(n).fill(-1);
    const seen = new Array(n).fill(false);
    seen[root] = true;
    const queue = [root];
    for (let i = 0; i < queue.length; i++) {
      const u = queue[i];
      for (const w of adj[u]) {
        if (!seen[w]) {
          seen[w] = true;
          parent[w] = u;
          queue.push(w);
        }
      }
    }
    let correct = 0;
    for (const [u, v] of guesses) if (parent[v] === u) correct++;
    if (correct >= k) answer++;
  }
  return answer;
}
