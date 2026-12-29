from collections import deque


def min_tools(tools, source, target):
    if source == target:
        return []
    holders = {}
    for i, tool in enumerate(tools):
        for fmt in tool:
            holders.setdefault(fmt, []).append(i)
    # For each format reached: the format before it and the tool that reached it.
    reached = {source: None}
    used = set()
    queue = deque([source])
    while queue:
        cur = queue.popleft()
        for i in holders.get(cur, []):
            if i in used:
                continue
            used.add(i)
            for nxt in tools[i]:
                if nxt not in reached:
                    reached[nxt] = (cur, i)
                    queue.append(nxt)
    path = []
    fmt = target
    while reached[fmt] is not None:
        prev, via = reached[fmt]
        path.append(via)
        fmt = prev
    path.reverse()
    return path
