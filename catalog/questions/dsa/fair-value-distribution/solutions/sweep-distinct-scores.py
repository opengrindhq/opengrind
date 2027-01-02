from collections import Counter


def assign_rewards(points: list[int], values: list[int]) -> list[int]:
    groups = sorted(Counter(points).items())
    pool = sorted(Counter(values).items())
    chosen = {}
    prev = -1
    j = 0
    for score, players in groups:
        while j < len(pool):
            value, copies = pool[j]
            if value > prev and copies >= players:
                break
            j += 1
        if j == len(pool):
            return []
        prev = value
        chosen[score] = value
        j += 1
    result = [chosen[p] for p in points]
    return result
