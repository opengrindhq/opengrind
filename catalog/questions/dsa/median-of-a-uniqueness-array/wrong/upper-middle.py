def median_of_uniqueness_array(nums: list[int]) -> int:
    n = len(nums)
    size = max(nums) + 1
    # Wrong on purpose: the place is halved and rounded down, which picks the larger of two middle entries.
    target = (n * (n + 1) // 2) // 2 + 1

    def count_at_most(k: int) -> int:
        seen = [0] * size
        distinct = left = total = 0
        for right, x in enumerate(nums):
            if seen[x] == 0:
                distinct += 1
            seen[x] += 1
            while distinct > k:
                seen[nums[left]] -= 1
                if seen[nums[left]] == 0:
                    distinct -= 1
                left += 1
            total += right - left + 1
        return total

    low, high = 1, len(set(nums))
    while low < high:
        mid = (low + high) // 2
        if count_at_most(mid) >= target:
            high = mid
        else:
            low = mid + 1
    return low
