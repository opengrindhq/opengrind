from math import gcd


def are_connected(n: int, threshold: int, queries: list[list[int]]) -> list[bool]:
    # Wrong on purpose: only a direct road counts, so a chain through other cities is ignored.
    return [gcd(a, b) > threshold for a, b in queries]
