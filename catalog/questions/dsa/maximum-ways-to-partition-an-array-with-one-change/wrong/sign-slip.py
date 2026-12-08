from collections import Counter


def ways_to_partition(nums: list[int], k: int) -> int:
    # Wrong on purpose: the split points after the changed element use the same direction as the ones before it.
    n = len(nums)
    total = sum(nums)
    before = [0] * (n + 1)
    for i, x in enumerate(nums):
        before[i + 1] = before[i] + x
    ahead = Counter(before[p] for p in range(1, n))
    behind = Counter()
    best = sum(1 for p in range(1, n) if 2 * before[p] == total)
    for i in range(n):
        if i > 0:
            ahead[before[i]] -= 1
            behind[before[i]] += 1
        delta = k - nums[i]
        ways = 0
        if (total + delta) % 2 == 0:
            ways += behind[(total + delta) // 2]
        if (total + delta) % 2 == 0:
            ways += ahead[(total + delta) // 2]
        best = max(best, ways)
    return best
