def count_pairs(n: int, edges: list[list[int]]) -> int:
    adj = {}
    for u, v in edges:
        adj.setdefault(u, []).append(v)
        adj.setdefault(v, []).append(u)

    visited = set()
    unreachable_pairs = 0
    # Bug: only accounts for nodes with edges, ignoring isolated nodes completely
    nodes_with_edges = list(adj.keys())
    remaining = len(nodes_with_edges)

    for i in nodes_with_edges:
        if i not in visited:
            visited.add(i)
            comp_size = 0
            stack = [i]
            while stack:
                curr = stack.pop()
                comp_size += 1
                for nxt in adj.get(curr, []):
                    if nxt not in visited:
                        visited.add(nxt)
                        stack.append(nxt)
            remaining -= comp_size
            unreachable_pairs += comp_size * remaining

    return unreachable_pairs
