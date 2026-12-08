from collections import Counter

MOD = 10**9 + 7


def count_sub_multisets(nums: list[int], l: int, r: int) -> int:
    counts = Counter(nums)
    zeros = counts.pop(0, 0)
    total = sum(nums)
    ways = [0] * (total + 1)
    ways[0] = 1
    for value, count in counts.items():
        # Try every number of copies, from 0 to count, for each sum, and add up the ways.
        new = [0] * (total + 1)
        for s in range(total + 1):
            acc = 0
            for k in range(count + 1):
                if s - k * value < 0:
                    break
                acc += ways[s - k * value]
            new[s] = acc % MOD
        ways = new
    return sum(ways[l:r + 1]) * (zeros + 1) % MOD
