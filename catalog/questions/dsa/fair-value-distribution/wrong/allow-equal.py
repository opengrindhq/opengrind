from collections import Counter


def assign_rewards(points: list[int], values: list[int]) -> list[int]:
    # Wrong on purpose: a later score may take the same reward value again.
    need = Counter(points)
    pool = sorted(Counter(values).items())
    prev = -1
    chosen = {}
    j = 0
    for score in sorted(need):
        while j < len(pool) and (pool[j][0] < prev or pool[j][1] < need[score]):
            j += 1
        if j == len(pool):
            return []
        prev = pool[j][0]
        chosen[score] = prev
    return [chosen[p] for p in points]
