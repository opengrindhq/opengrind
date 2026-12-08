from collections import Counter


def max_packed(items: list[int]) -> int:
    freqs = sorted(Counter(items).values(), reverse=True)
    total = 0
    cap = len(items)
    for f in freqs:
        take = min(f, cap)
        if take <= 0:
            break
        total += take
        cap = take - 1
    return total
