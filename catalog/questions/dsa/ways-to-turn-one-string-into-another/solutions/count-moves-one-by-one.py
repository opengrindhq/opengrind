MOD = 10**9 + 7


def number_of_ways(s: str, t: str, k: int) -> int:
    n = len(s)
    doubled = s + s
    if t not in doubled:
        return 0
    period = doubled.find(s, 1)
    copies = n // period
    same = 1 if s == t else 0
    # After each move: ways to stand on the start, and ways to stand on one fixed other rotation.
    start, other = 1, 0
    for _ in range(k):
        start, other = (n - 1) * other % MOD, (start + (n - 2) * other) % MOD
    return (same * start + (copies - same) * other) % MOD
