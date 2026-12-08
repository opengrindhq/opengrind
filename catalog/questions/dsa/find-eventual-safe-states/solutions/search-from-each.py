def eventual_safe_nodes(graph):
    return [start for start in range(len(graph)) if not reaches_loop(graph, start)]


def reaches_loop(graph, start):
    # Depth-first search over the routes out of start. A route that returns to a node on the current
    # route has gone round a loop.
    state = {start: 1}  # 1 while the node is on the current route, 2 once all its routes are explored
    stack = [(start, 0)]
    while stack:
        node, i = stack.pop()
        if i < len(graph[node]):
            stack.append((node, i + 1))
            nxt = graph[node][i]
            if nxt not in state:
                state[nxt] = 1
                stack.append((nxt, 0))
            elif state[nxt] == 1:
                return True
        else:
            state[node] = 2
    return False
