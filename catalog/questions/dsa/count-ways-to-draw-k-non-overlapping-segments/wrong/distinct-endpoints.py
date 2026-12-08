from math import comb


def count_segment_sets(n: int, k: int) -> int:
    # Wrong on purpose: treats all 2k endpoints as different points, so segments can never touch.
    return comb(n, 2 * k) % (10**9 + 7)
