def eventual_safe_nodes(graph):
    safe = []
    for start in range(len(graph)):
        visited = []
        loop = find_loop(graph, start, visited)
        if not loop:
            safe.append(start)
    return safe


def find_loop(graph, start, visited):
    # Depth-first search over the routes out of start. A route that returns to a node already on it
    # has gone round a loop: return that loop's nodes, or an empty list when every route ends.
    state = {start: 1}  # 1 while the node is on the current route, 2 once all its routes are explored
    visited.append(start)
    route = [(start, 0)]  # each node on the route, and which of its arrows to try next
    while route:
        node, i = route.pop()
        if i < len(graph[node]):
            route.append((node, i + 1))
            target = graph[node][i]
            if target not in state:
                state[target] = 1
                visited.append(target)
                route.append((target, 0))
            elif state[target] == 1:
                nodes = [on_route for on_route, _ in route]
                return nodes[nodes.index(target):]
        else:
            state[node] = 2
    return []
