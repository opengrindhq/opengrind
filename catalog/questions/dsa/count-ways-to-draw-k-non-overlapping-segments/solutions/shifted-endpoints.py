from math import comb


def count_segment_sets(n: int, k: int) -> int:
    # Shifting the endpoints turns the count into choosing 2k values from n + k - 1 positions.
    return comb(n + k - 1, 2 * k) % (10**9 + 7)
