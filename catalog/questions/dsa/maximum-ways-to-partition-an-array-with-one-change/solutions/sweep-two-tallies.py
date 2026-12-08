from collections import Counter


def ways_to_partition(nums: list[int], k: int) -> int:
    n = len(nums)
    total = sum(nums)
    # before[p] is the sum of the first p elements. Split point p works when before[p] is half the total.
    before = [0] * (n + 1)
    for i, x in enumerate(nums):
        before[i + 1] = before[i] + x
    ahead = Counter(before[p] for p in range(1, n))  # split points after the element being changed
    behind = Counter()                               # split points before it
    best = sum(1 for p in range(1, n) if 2 * before[p] == total)
    for i in range(n):
        if i > 0:
            ahead[before[i]] -= 1
            behind[before[i]] += 1
        delta = k - nums[i]
        ways = 0
        # Split points before element i keep their sums, and the total moves by delta.
        if (total + delta) % 2 == 0:
            ways += behind[(total + delta) // 2]
        # Split points after element i move by delta too, so their target moves the other way.
        if (total - delta) % 2 == 0:
            ways += ahead[(total - delta) // 2]
        best = max(best, ways)
    return best
