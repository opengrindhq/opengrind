from itertools import accumulate, chain
from operator import mul


def count_rising_quadruplets(nums: list[int]) -> int:
    n = len(nums)
    # above[u]: how many values above u still sit after the current position.
    above = [0] * (n + 1)
    still = [1] * (n + 1)
    still[0] = 0
    still[nums[0]] = 0
    run = 0
    for u in range(n, -1, -1):
        above[u] = run
        run += still[u]
    total = 0
    for k in range(n):
        v = nums[k]
        if k:
            # The position k is now the third one, so its value leaves the "after" counts.
            above[:v] = [x - 1 for x in above[:v]]
        if k < 2:
            continue
        # A second value can only be bigger than v, so the other values count as zero.
        masked = [0] * (v + 1) + above[v + 1:]
        smaller_before = accumulate(chain((0,), map(v.__gt__, nums[:k - 1])))
        total += sum(map(mul, smaller_before, map(masked.__getitem__, nums[:k])))
    return total
