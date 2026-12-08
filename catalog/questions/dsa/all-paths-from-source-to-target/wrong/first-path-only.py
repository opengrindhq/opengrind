def all_paths_source_target(graph):
    target = len(graph) - 1
    route = [0]

    def walk(node):
        if node == target:
            return list(route)
        for nxt in graph[node]:
            route.append(nxt)
            found = walk(nxt)
            route.pop()
            if found is not None:
                return found
        return None

    found = walk(0)
    return [] if found is None else [found]
