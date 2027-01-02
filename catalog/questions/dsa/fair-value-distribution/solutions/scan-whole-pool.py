from collections import Counter


def assign_rewards(points: list[int], values: list[int]) -> list[int]:
    groups = sorted(Counter(points).items())
    pool = list(Counter(values).items())
    chosen = {}
    prev = -1
    for score, players in groups:
        best = -1
        for j in range(len(pool)):
            value, copies = pool[j]
            if value > prev and copies >= players:
                if best == -1 or value < pool[best][0]:
                    best = j
        if best == -1:
            return []
        prev = pool[best][0]
        chosen[score] = prev
    result = [chosen[p] for p in points]
    return result
