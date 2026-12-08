def min_operations(s: str, letters: list[str], k: int) -> int:
    # Wrong on purpose: keeps the most common letter of each group, even when letters does not hold it.
    total = 0
    for r in range(k):
        group = s[r::k]
        total += len(group) - max(group.count(c) for c in set(group))
    return total
