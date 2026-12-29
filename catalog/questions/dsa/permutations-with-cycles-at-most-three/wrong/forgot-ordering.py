def count_permutations(n: int) -> int:
    # Wrong on purpose: the cycle of three gets only n - 1 choices instead of (n - 1)(n - 2).
    MOD = 1_000_000_007
    ways = [0] * (n + 1)
    ways[0] = 1
    for i in range(1, n + 1):
        partners = i - 1
        less1 = ways[i - 1]
        less2 = ways[i - 2] if i >= 2 else 0
        less3 = ways[i - 3] if i >= 3 else 0
        pairs = partners * less2
        threes = partners * less3
        total = (less1 + pairs + threes) % MOD
        ways[i] = total
    return ways[n]
