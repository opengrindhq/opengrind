def count_complete_day_pairs(hours: list[int]) -> int:
    seen = [0] * 24
    pairs = 0
    for h in hours:
        leftover = h % 24
        pairs += seen[(24 - leftover) % 24]
        seen[leftover] += 1
    return pairs
