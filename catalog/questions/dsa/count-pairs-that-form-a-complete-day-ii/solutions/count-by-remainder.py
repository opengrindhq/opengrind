def count_complete_day_pairs(hours: list[int]) -> int:
    count = [0] * 24  # how many earlier hours had each remainder when divided by 24
    pairs = 0
    for h in hours:
        r = h % 24
        pairs += count[(24 - r) % 24]
        count[r] += 1
    return pairs
