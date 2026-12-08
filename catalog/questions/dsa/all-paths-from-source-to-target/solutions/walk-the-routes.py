def all_paths_source_target(graph):
    target = len(graph) - 1
    route = [0]
    routes = []

    def walk(node):
        if node == target:
            routes.append(list(route))  # a copy: the route keeps changing
            return
        for nxt in graph[node]:
            route.append(nxt)
            walk(nxt)
            route.pop()

    walk(0)
    return routes
