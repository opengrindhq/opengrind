def count_permutations(n: int) -> int:
    MOD = 1_000_000_007
    ways = [0] * (n + 1)  # ways[k]: how many permutations of k items count
    ways[0] = 1           # no items: one way, do nothing
    for i in range(1, n + 1):
        partners = i - 1             # where item i can move to
        orders = partners * (i - 2)  # and then where that item can move to
        less1 = ways[i - 1]
        less2 = ways[i - 2] if i >= 2 else 0
        less3 = ways[i - 3] if i >= 3 else 0
        pairs = partners * less2
        threes = orders * less3
        total = (less1 + pairs + threes) % MOD
        ways[i] = total
    return ways[n]
