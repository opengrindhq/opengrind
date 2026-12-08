import heapq


def minimum_difference(nums: list[int]) -> int:
    # Wrong on purpose: the cut at 2n is never tried, so the right half is never the final n values.
    n = len(nums) // 3
    left = [0] * (2 * n + 1)
    keep = [-x for x in nums[:n]]
    heapq.heapify(keep)
    total = sum(nums[:n])
    left[n] = total
    for k in range(n, 2 * n):
        heapq.heappush(keep, -nums[k])
        total += nums[k] + heapq.heappop(keep)
        left[k + 1] = total
    right = [0] * (2 * n + 1)
    big = nums[2 * n:]
    heapq.heapify(big)
    total = sum(big)
    right[2 * n] = total
    for k in range(2 * n - 1, n - 1, -1):
        heapq.heappush(big, nums[k])
        total += nums[k] - heapq.heappop(big)
        right[k] = total
    return min(left[k] - right[k] for k in range(n, 2 * n))
