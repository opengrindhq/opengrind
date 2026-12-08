def min_max_ratio(soldiers: list[int], tanks: int) -> float:
    # Wrong on purpose: each spare tank goes to the battalion with the most soldiers, ignoring tanks already sent.
    n = len(soldiers)
    alloc = [1] * n
    for _ in range(tanks - n):
        i = max(range(n), key=lambda j: soldiers[j])
        alloc[i] += 1
    return max(soldiers[j] / alloc[j] for j in range(n))
