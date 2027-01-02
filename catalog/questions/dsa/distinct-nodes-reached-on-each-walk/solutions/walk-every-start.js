function countVisitedNodes(edges) {
  const answer = [];
  for (let start = 0; start < edges.length; start++) {
    const seen = new Set();
    let node = start;
    while (!seen.has(node)) {
      seen.add(node);
      node = edges[node];
    }
    answer.push(seen.size);
  }
  return answer;
}
