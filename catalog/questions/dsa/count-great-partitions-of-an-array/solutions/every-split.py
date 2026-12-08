def count_partitions(nums: list[int], k: int) -> int:
    total = sum(nums)
    n = len(nums)
    great = 0
    # Bit i of mask says which group element i goes into.
    for mask in range(1 << n):
        first = sum(nums[i] for i in range(n) if mask >> i & 1)
        if first >= k and total - first >= k:
            great += 1
    return great % (10**9 + 7)
