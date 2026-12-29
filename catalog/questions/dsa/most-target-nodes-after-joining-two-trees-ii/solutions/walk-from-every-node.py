def max_target_nodes(edges1: list[list[int]], edges2: list[list[int]]) -> list[int]:
    links1 = neighbours(edges1)
    links2 = neighbours(edges2)
    own_counts = []
    for i in range(len(links1)):
        dist = walk(links1, i)
        targets = [u for u, d in enumerate(dist) if d % 2 == 0]
        own = len(targets)
        own_counts.append(own)
    best_gain = 0
    for partner in range(len(links2)):
        # i is one edge away from its partner, so it is one step further from every node than the partner is.
        from_i = [d + 1 for d in walk(links2, partner)]
        gained = [u for u, d in enumerate(from_i) if d % 2 == 0]
        gain = len(gained)
        best_gain = max(best_gain, gain)
    return [own + best_gain for own in own_counts]


def neighbours(edges: list[list[int]]) -> list[list[int]]:
    links = [[] for _ in range(len(edges) + 1)]
    for a, b in edges:
        links[a].append(b)
        links[b].append(a)
    return links


# The number of steps from start to every node of its tree, one level at a time.
def walk(links: list[list[int]], start: int) -> list[int]:
    dist, level, steps = {}, [start], 0
    while level:
        dist.update(dict.fromkeys(level, steps))
        level, steps = [u for v in level for u in links[v] if u not in dist], steps + 1
    return [dist[u] for u in range(len(links))]
