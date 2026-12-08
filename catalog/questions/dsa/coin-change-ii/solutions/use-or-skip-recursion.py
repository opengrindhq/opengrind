from typing import List


def change(amount: int, coins: List[int]) -> int:
    def count(i, rest):
        # Ways to pay `rest` with coins[i:] only. Either never use coins[i] again,
        # or use it once more and stay on it, because it may be used again.
        if rest == 0:
            return 1
        if i == len(coins):
            return 0
        ways = count(i + 1, rest)
        if coins[i] <= rest:
            ways += count(i, rest - coins[i])
        return ways

    return count(0, amount)
