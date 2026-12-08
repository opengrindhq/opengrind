from itertools import permutations


def max_good_number(nums: list[int]) -> int:
    best = 0
    for order in permutations(nums):
        joined = "".join(format(x, "b") for x in order)
        best = max(best, int(joined, 2))
    return best
