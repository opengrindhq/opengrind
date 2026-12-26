from bisect import bisect_left, bisect_right

MOD = 10**9 + 7


def ways_to_split(nums: list[int]) -> int:
    n = len(nums)
    prefix = [0] * (n + 1)
    for i, x in enumerate(nums):
        prefix[i + 1] = prefix[i] + x
    total = prefix[n]
    ways = 0
    for a in range(1, n - 1):
        left = prefix[a]
        half = (total - left) // 2
        # The middle must reach the left's sum, and take at most half of what the left leaves.
        # So the total before the second cut lies between least and most.
        least = left + left
        most = left + half
        low = max(a + 1, bisect_left(prefix, least))
        high = min(n - 1, bisect_right(prefix, most) - 1)
        if low <= high:
            ways = (ways + high - low + 1) % MOD
    return ways
