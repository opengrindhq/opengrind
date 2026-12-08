from collections import Counter
from math import factorial, isqrt


def num_squareful_perms(nums):
    n = len(nums)
    ok = [[isqrt(nums[i] + nums[j]) ** 2 == nums[i] + nums[j] for j in range(n)] for i in range(n)]
    ways = [[0] * n for _ in range(1 << n)]
    for i in range(n):
        ways[1 << i][i] = 1
    for used in range(1, 1 << n):
        for last in range(n):
            count = ways[used][last]
            if count == 0:
                continue
            for nxt in range(n):
                if not (used >> nxt) & 1 and ok[last][nxt]:
                    ways[used | (1 << nxt)][nxt] += count
    total = sum(ways[(1 << n) - 1])
    for count in Counter(nums).values():
        total //= factorial(count)
    return total
