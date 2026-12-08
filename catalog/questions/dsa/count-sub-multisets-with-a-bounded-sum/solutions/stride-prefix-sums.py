from collections import Counter
from itertools import accumulate

MOD = 10**9 + 7


def count_sub_multisets(nums: list[int], l: int, r: int) -> int:
    counts = Counter(nums)
    zeros = counts.pop(0, 0)
    total = sum(nums)
    # ways[s] counts the sub-multisets of the values handled so far whose sum is s.
    ways = [0] * (total + 1)
    ways[0] = 1
    for value, count in counts.items():
        # Running sums along each chain of sums that differ by value: summed[s] adds ways[s], ways[s - value], and so on.
        summed = [0] * (total + 1)
        for start in range(value):
            summed[start::value] = accumulate(ways[start::value])
        # Taking 0 to count copies covers a window of count + 1 steps, so it is a difference of two running sums.
        step = (count + 1) * value
        ways = [(a - b) % MOD for a, b in zip(summed, [0] * step + summed)]
    return sum(ways[l:r + 1]) * (zeros + 1) % MOD
