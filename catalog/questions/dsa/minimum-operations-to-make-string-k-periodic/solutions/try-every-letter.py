def min_operations(s: str, letters: list[str], k: int) -> int:
    total = 0
    for r in range(k):
        group = s[r::k]
        best = len(group)
        for c in letters:
            changes = 0
            for x in group:
                if x != c:
                    changes += 1
            best = min(best, changes)
        total += best
    return total
