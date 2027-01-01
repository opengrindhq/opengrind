def count_subarrays(nums: list[int], k: int) -> int:
    n = len(nums)
    count = 0
    for left in range(n):
        for right in range(left, n):
            ordered = sorted(nums[left:right + 1])
            size = right - left + 1
            # The middle place. For an even size this is the left of the two middle places.
            middle = (size - 1) // 2
            median = ordered[middle]
            if median == k:
                count += 1
    return count
