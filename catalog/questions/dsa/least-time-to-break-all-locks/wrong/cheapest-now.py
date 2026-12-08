def find_minimum_time(strength: list[int], k: int) -> int:
    # Wrong on purpose: always break the lock that takes the fewest minutes at the current factor.
    left = list(range(len(strength)))
    factor, total = 1, 0
    while left:
        i = min(left, key=lambda j: (-(-strength[j] // factor), j))
        total += -(-strength[i] // factor)
        left.remove(i)
        factor += k
    return total
