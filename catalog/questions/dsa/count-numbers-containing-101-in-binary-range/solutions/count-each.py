def count_pattern_matches(low: int, high: int) -> int:
    total = 0
    for x in range(low, high + 1):
        text = format(x, 'b')
        if '101' in text:
            total += 1
    return total
