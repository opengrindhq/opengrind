def find_smallest_set_of_vertices(n: int, edges: list[list[int]]) -> list[int]:
    parents = [[] for _ in range(n)]
    for a, b in edges:
        parents[b].append(a)
    starts = []
    for v in range(n):
        # Walk backwards from v over every node that leads into it.
        seen = {v}
        stack = [v]
        while stack:
            w = stack.pop()
            for p in parents[w]:
                if p not in seen:
                    seen.add(p)
                    stack.append(p)
        others = len(seen) - 1
        if others == 0:
            starts.append(v)
    return starts
