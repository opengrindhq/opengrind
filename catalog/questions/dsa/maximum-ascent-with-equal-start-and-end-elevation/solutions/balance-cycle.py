from math import gcd


def max_ascent(days: int, up: int, down: int) -> int:
    g = gcd(up, down)
    block_days = (up + down) // g
    block_gain = up * down // g
    return (days // block_days) * block_gain
