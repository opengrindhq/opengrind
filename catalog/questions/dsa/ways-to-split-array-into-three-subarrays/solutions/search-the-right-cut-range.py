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
        # The middle cut b must satisfy 2 * prefix[b] >= 2 * prefix[a] (left <= middle), and
        # 2 * prefix[b] <= total + prefix[a] (middle <= right). Both are monotone in b.
        low = max(a + 1, bisect_left(prefix, 2 * prefix[a]))
        high = min(n - 1, bisect_right(prefix, (total + prefix[a]) // 2) - 1)
        if low <= high:
            ways = (ways + high - low + 1) % MOD
    return ways
