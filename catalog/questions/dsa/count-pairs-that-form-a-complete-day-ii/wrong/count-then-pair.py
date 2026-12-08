def count_complete_day_pairs(hours: list[int]) -> int:
    # Wrong on purpose: adds the hour to its group before looking for partners, so an hour can pair with itself.
    count = [0] * 24
    pairs = 0
    for h in hours:
        r = h % 24
        count[r] += 1
        pairs += count[(24 - r) % 24]
    return pairs
