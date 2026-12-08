def count_pattern_matches(low: int, high: int) -> int:
    total = 0
    for x in range(low, high + 1):
        if '101' in format(x, 'b'):
            total += 1
    return total
