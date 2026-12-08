def count_complete_day_pairs(hours: list[int]) -> int:
    seen = {}
    pairs = 0
    for h in hours:
        leftover = h % 24
        pairs += seen.get(24 - leftover, 0)
        seen[leftover] = seen.get(leftover, 0) + 1
    return pairs
