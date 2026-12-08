function allPathsSourceTarget(graph) {
  const routes = [];
  const route = [0];
  const walk = (node) => {
    if (node === graph.length - 1) {
      routes.push([...route]); // a copy: the route keeps changing
      return;
    }
    for (const next of graph[node]) {
      route.push(next);
      walk(next);
      route.pop();
    }
  };
  walk(0);
  return routes;
}
