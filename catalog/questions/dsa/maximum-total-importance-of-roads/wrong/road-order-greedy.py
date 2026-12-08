def maximum_importance(n: int, roads: list[list[int]]) -> int:
    # Walk the roads as listed; every end without a value takes the largest one still free.
    value = [0] * n
    nxt = n
    total = 0
    for a, b in roads:
        for c in (a, b):
            if value[c] == 0:
                value[c] = nxt
                nxt -= 1
        total += value[a] + value[b]
    # Cities with no roads are left with the smallest values; they add nothing.
    return total
