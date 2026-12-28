def count_groups(nums: list[int]) -> int:
    n = len(nums)
    total = 0
    for first in range(n - 1):
        for second in range(first + 1, n):
            pair_sum = nums[first] + nums[second]
            found = 1 if pair_sum % 3 == 0 else 0  # the pair on its own
            for third in range(second + 1, n):
                if (pair_sum + nums[third]) % 3 == 0:
                    found += 1
            total += found
    return total
