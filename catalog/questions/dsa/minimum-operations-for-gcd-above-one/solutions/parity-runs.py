from math import gcd


def min_operations(values: list[int]) -> int:
    g = 0
    for v in values:
        g = gcd(g, v)
    if g > 1:
        return 0
    odd_count = 0
    odd_blocks = 0
    length = 0
    for v in values:
        if v % 2 == 1:
            odd_count += 1
            length += 1
        else:
            if length % 2 == 1:
                odd_blocks += 1
            length = 0
    if length % 2 == 1:
        odd_blocks += 1
    return (odd_count + 3 * odd_blocks) // 2
