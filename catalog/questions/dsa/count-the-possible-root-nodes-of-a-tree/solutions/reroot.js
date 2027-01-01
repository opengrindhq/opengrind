function rootCount(edges, guesses, k) {
  const n = edges.length + 1;
  const adj = Array.from({ length: n }, () => []);
  for (const [a, b] of edges) {
    adj[a].push(b);
    adj[b].push(a);
  }
  const guessed = new Set();
  for (const [u, v] of guesses) guessed.add(u * n + v);
  const parent = new Array(n).fill(-1);
  const seen = new Array(n).fill(false);
  const order = [0];
  seen[0] = true;
  for (let i = 0; i < order.length; i++) {
    const u = order[i];
    for (const w of adj[u]) {
      if (!seen[w]) {
        seen[w] = true;
        parent[w] = u;
        order.push(w);
      }
    }
  }
  const correct = new Array(n).fill(0);
  for (const [u, v] of guesses) if (parent[v] === u) correct[0]++;
  for (let i = 1; i < n; i++) {
    const v = order[i], p = parent[v];
    // Moving the root from p to v swaps who is the parent on this one edge, and on no other.
    const lost = guessed.has(p * n + v) ? 1 : 0;
    const gained = guessed.has(v * n + p) ? 1 : 0;
    correct[v] = correct[p] - lost + gained;
  }
  let answer = 0;
  for (const c of correct) if (c >= k) answer++;
  return answer;
}
