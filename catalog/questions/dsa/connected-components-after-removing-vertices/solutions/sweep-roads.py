def components_after_removal(n: int, edges: list[list[int]], invaders: list[int]) -> list[list[int]]:
    gone = set(invaders)
    grouped = [False] * n
    result = []
    for start in range(n):
        if start in gone or grouped[start]:
            continue
        grouped[start] = True
        group = [start]
        grew = True
        while grew:
            grew = False
            for u, v in edges:
                if u in gone or v in gone or grouped[u] == grouped[v]:
                    continue
                # One end is in the group and the other isn't: pull that one in.
                joined = v if grouped[u] else u
                grouped[joined] = True
                group.append(joined)
                grew = True
        result.append(sorted(group))
    return result
