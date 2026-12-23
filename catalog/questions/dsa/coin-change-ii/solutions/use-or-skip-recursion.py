from typing import List


def change(amount: int, coins: List[int]) -> int:
    def count(i, rest):
        # Ways to pay `rest` with coins[i:] only. Either never use coins[i] again,
        # or use it once more and stay on it, because it may be used again.
        if rest == 0:
            return 1
        if i == len(coins):
            return 0
        coin = coins[i]
        skip = count(i + 1, rest)
        use = 0
        left = rest - coin
        if left >= 0:
            use = count(i, left)
        ways = skip + use
        return ways

    return count(0, amount)
