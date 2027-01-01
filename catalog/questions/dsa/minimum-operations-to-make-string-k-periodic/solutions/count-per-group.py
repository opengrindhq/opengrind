def min_operations(s: str, letters: list[str], k: int) -> int:
    allowed = set(letters)
    total = 0
    for r in range(k):
        count = {}
        size = 0
        for i in range(r, len(s), k):
            count[s[i]] = count.get(s[i], 0) + 1
            size += 1
        best = 0
        for c in allowed:
            best = max(best, count.get(c, 0))
        changes = size - best
        total += changes
    return total
