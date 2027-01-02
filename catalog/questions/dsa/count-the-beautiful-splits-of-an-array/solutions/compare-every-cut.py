def beautiful_splits(nums: list[int]) -> int:
    n = len(nums)
    count = 0
    for first in range(1, n - 1):  # the length of nums1
        for second in range(1, n - first):  # the length of nums2
            last = first + second  # where nums3 starts
            third = n - last  # the length of nums3
            # how many elements of nums1 match the start of nums2
            front = 0
            if first <= second:
                while front < first and nums[front] == nums[first + front]:
                    front += 1
            # how many elements of nums2 match the start of nums3
            middle = 0
            if second <= third:
                while middle < second and nums[first + middle] == nums[last + middle]:
                    middle += 1
            if front == first or middle == second:
                count += 1
    return count
