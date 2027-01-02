def count_visited_nodes(edges):
    n = len(edges)
    answer = [0] * n
    state = [0] * n  # 0 unseen, 1 on the current walk, 2 finished
    for start in range(n):
        if state[start]:
            continue
        path = []
        node = start
        while state[node] == 0:
            state[node] = 1
            path.append(node)
            node = edges[node]
        end = len(path)
        if state[node] == 1:
            # The walk closed a loop: every node from `node` onward is on it.
            idx = path.index(node)
            loop = len(path) - idx
            for v in path[idx:]:
                answer[v] = loop
                state[v] = 2
            end = idx
        # The rest of the walk leads somewhere already known, one step further on.
        for v in reversed(path[:end]):
            after = edges[v]
            answer[v] = answer[after] + 1
            state[v] = 2
    return answer
