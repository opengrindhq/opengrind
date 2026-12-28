from collections import Counter


def max_packed(items: list[int]) -> int:
    # Wrong on purpose: the types are taken in the order they first appear, not by how many items they have.
    freqs = list(Counter(items).values())
    total = 0
    cap = len(items)
    for f in freqs:
        take = min(f, cap)
        if take <= 0:
            break
        total += take
        cap = take - 1
    return total
