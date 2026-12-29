def median_of_uniqueness_array(nums: list[int]) -> int:
    n = len(nums)
    size = max(nums) + 1
    subarrays = n * (n + 1) // 2
    # The median's place in the sorted list, counted from 1: the smaller of two middle entries.
    place = (subarrays - 1) // 2 + 1

    low, high = 1, len(set(nums))
    while low < high:
        mid = (low + high) // 2
        # Count the subarrays with at most mid different values.
        seen = [0] * size
        distinct = left = count = 0
        for right, x in enumerate(nums):
            if seen[x] == 0:
                distinct += 1
            seen[x] += 1
            while distinct > mid:
                gone = nums[left]
                seen[gone] -= 1
                if seen[gone] == 0:
                    distinct -= 1
                left += 1
            width = right - left + 1
            count += width
        if count >= place:
            high = mid
        else:
            low = mid + 1
    return low
