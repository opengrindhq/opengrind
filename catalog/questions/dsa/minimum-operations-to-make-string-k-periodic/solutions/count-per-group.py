def min_operations(s: str, letters: list[str], k: int) -> int:
    allowed = set(letters)
    total = 0
    for r in range(k):
        group = s[r::k]
        best = max((group.count(c) for c in allowed), default=0)
        total += len(group) - best
    return total
