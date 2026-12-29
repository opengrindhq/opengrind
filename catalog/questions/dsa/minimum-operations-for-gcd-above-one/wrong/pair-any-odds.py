from math import gcd


def min_operations(values: list[int]) -> int:
    # Wrong on purpose: pairs odd values even when they are not neighbours.
    g = 0
    for v in values:
        g = gcd(g, v)
    if g > 1:
        return 0
    odd_count = 0
    for v in values:
        if v % 2 == 1:
            odd_count += 1
    return (odd_count + 1) // 2
