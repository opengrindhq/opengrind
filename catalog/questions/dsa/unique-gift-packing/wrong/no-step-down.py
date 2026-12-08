from collections import Counter


def max_packed(items: list[int]) -> int:
    # Wrong on purpose: each type may repeat the previous pick instead of going one lower.
    freqs = sorted(Counter(items).values(), reverse=True)
    total = 0
    cap = len(items)
    for f in freqs:
        take = min(f, cap)
        if take <= 0:
            break
        total += take
        cap = take
    return total
