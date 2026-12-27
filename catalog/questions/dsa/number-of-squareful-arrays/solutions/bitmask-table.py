from collections import Counter
from math import factorial, isqrt


def num_squareful_perms(nums):
    n = len(nums)
    sums = [[a + b for b in nums] for a in nums]
    fits = [[j for j in range(n) if isqrt(row[j]) ** 2 == row[j]] for row in sums]
    ways = [[0] * n for _ in range(1 << n)]
    for i in range(n):
        ways[1 << i][i] = 1
    for used in range(1, 1 << n):
        for last, count in enumerate(ways[used]):
            if count == 0:
                continue
            for nxt in fits[last]:
                if not (used >> nxt) & 1:
                    ways[used | (1 << nxt)][nxt] += count
    total = sum(ways[(1 << n) - 1])
    answer = total
    for count in Counter(nums).values():
        answer //= factorial(count)
    return answer
