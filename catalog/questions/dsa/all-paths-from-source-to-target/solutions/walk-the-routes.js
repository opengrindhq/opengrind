function allPathsSourceTarget(graph) {
  const target = graph.length - 1;
  const routes = [];
  const route = [0];
  const walk = (node) => {
    if (node === target) {
      routes.push([...route]); // a copy: the route keeps changing
      return;
    }
    for (const nxt of graph[node]) {
      route.push(nxt);
      walk(nxt);
      route.pop(); // take it off again, so the next arrow starts from this node
    }
  };
  walk(0);
  return routes;
}
