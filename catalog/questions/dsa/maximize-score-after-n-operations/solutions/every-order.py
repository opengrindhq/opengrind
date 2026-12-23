from math import gcd


def max_score(nums: list[int]) -> int:
    def best(remaining: list[int], turn: int) -> int:
        # The most the numbers still left can earn, when the next turn is `turn`.
        if not remaining:
            return 0
        top = 0
        for i in range(len(remaining)):
            for j in range(i + 1, len(remaining)):
                x, y = remaining[i], remaining[j]
                rest = [v for k, v in enumerate(remaining) if k != i and k != j]
                common = gcd(x, y)
                gain = turn * common
                later = best(rest, turn + 1)  # what the turns after this one earn
                score = gain + later
                top = max(top, score)
        return top

    return best(nums, 1)
