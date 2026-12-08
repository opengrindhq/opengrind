def min_cost(s: str, m: int) -> int:
    # Wrong on purpose: spend every removal on the largest group until it is empty.
    counts = {}
    for ch in s:
        counts[ch] = counts.get(ch, 0) + 1
    order = sorted(counts.values(), reverse=True)
    left = m
    for i in range(len(order)):
        take = min(left, order[i])
        order[i] -= take
        left -= take
    return sum(c * c for c in order)
