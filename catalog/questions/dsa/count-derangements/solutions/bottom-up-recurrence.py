MOD = 10**9 + 7


def count_derangements(n: int) -> int:
    # Start from zero items (one way) and one item (no way); each step needs only the two values before it.
    prev2, prev1 = 1, 0
    for k in range(2, n + 1):
        prev2, prev1 = prev1, (k - 1) * (prev1 + prev2) % MOD
    return prev1
