import sys

MOD = 1_000_000_007


def count_gapped_combinations(coins: list[int], target: int, gap: int) -> int:
    # A coin of 1 makes the recursion target calls deep; raise the limit if needed, never lower it.
    sys.setrecursionlimit(max(sys.getrecursionlimit(), target + 100))

    def build(rest, before, last):
        # Ways to pay `rest` after paying the coins `before` and then `last` (0 for none yet).
        differ = before - last
        if before > 0 and 0 < differ < gap:
            return 0  # two denominations too close together
        if rest == 0:
            return 1
        ways = 0
        for coin in coins:
            # Largest coin first: never pay a coin bigger than the one before it.
            if coin <= rest and (last == 0 or coin <= last):
                left = rest - coin
                ways += build(left, last, coin)
        return ways % MOD

    return build(target, 0, 0)
