MOD = 10**9 + 7


def count_partitions(nums: list[int], k: int) -> int:
    n = len(nums)
    great = 0
    for mask in range(1 << n):
        # Bit i of mask says whether nums[i] is in group one.
        first = [nums[i] for i in range(n) if mask >> i & 1]
        second = [nums[i] for i in range(n) if not mask >> i & 1]
        first_sum = sum(first)
        second_sum = sum(second)
        smaller = min(first_sum, second_sum)
        if smaller >= k:  # both groups reach k
            great += 1
    return great % MOD
