def maximum_beauty(flowers: list[int], new_flowers: int, target: int, full: int, partial: int) -> int:
    flowers = sorted(flowers)
    n = len(flowers)
    if flowers[0] >= target:
        return n * full
    best = 0
    for c in range(n + 1):
        rest = n - c  # the smallest gardens stay incomplete
        cost_complete = sum(max(0, target - f) for f in flowers[rest:])
        if cost_complete > new_flowers:
            break
        if c == n:
            score = n * full
            best = max(best, score)
            break
        budget = new_flowers - cost_complete
        level = flowers[0]
        while level + 1 < target:
            # Add up what lifting every garden below level + 1 costs.
            cost = sum(max(0, level + 1 - f) for f in flowers[:rest])
            if cost > budget:
                break
            level += 1
        score = c * full + level * partial
        best = max(best, score)
    return best
