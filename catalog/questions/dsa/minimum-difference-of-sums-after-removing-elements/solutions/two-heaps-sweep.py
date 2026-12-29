import heapq


def minimum_difference(nums: list[int]) -> int:
    n = len(nums) // 3
    # A cut k puts nums[:k] on its left and nums[k:] on its right, for k from n to 2n.
    # left[k]: sum of the n smallest values before the cut.
    left = [0] * (2 * n + 1)
    keep = [-x for x in nums[:n]]  # negated, so the largest value held is in front
    heapq.heapify(keep)
    low = sum(nums[:n])
    left[n] = low
    for k in range(n + 1, 2 * n + 1):
        value = nums[k - 1]
        heapq.heappush(keep, -value)
        dropped = -heapq.heappop(keep)
        low += value - dropped
        left[k] = low
    # right[k]: sum of the n largest values after the cut.
    right = [0] * (2 * n + 1)
    big = nums[2 * n:]
    heapq.heapify(big)
    high = sum(big)
    right[2 * n] = high
    for k in range(2 * n - 1, n - 1, -1):
        value = nums[k]
        heapq.heappush(big, value)
        dropped = heapq.heappop(big)
        high += value - dropped
        right[k] = high
    best = float("inf")
    for k in range(n, 2 * n + 1):
        gap = left[k] - right[k]
        best = min(best, gap)
    return best
