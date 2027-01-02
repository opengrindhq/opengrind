def find_minimum_time(strength: list[int], k: int) -> int:
    # Wrong on purpose: always break the lock that takes the fewest minutes at the current factor.
    left = list(range(len(strength)))
    factor, total = 1, 0
    while left:
        minutes = [-(-s // factor) for s in strength]
        i = min(left, key=lambda j: (minutes[j], j))
        fewest = minutes[i]
        total += fewest
        left.remove(i)
        factor += k
    return total
