from math import gcd


def max_score(nums: list[int]) -> int:
    def best(remaining: list[int], turn: int) -> int:
        if not remaining:
            return 0
        top = 0
        for i in range(len(remaining)):
            for j in range(i + 1, len(remaining)):
                rest = [v for k, v in enumerate(remaining) if k != i and k != j]
                score = turn * gcd(remaining[i], remaining[j]) + best(rest, turn + 1)
                top = max(top, score)
        return top

    return best(nums, 1)
