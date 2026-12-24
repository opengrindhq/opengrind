def count_triplets(nums, target):
    nums = sorted(nums)
    n = len(nums)
    count = 0
    for i in range(n - 2):
        left, right = i + 1, n - 1
        while left < right:
            partners = right - left  # every position after left, up to right
            triple_sum = nums[i] + nums[left] + nums[right]
            if triple_sum < target:
                # Below the target with the largest partner, so below it with every partner.
                count += partners
                left += 1
            else:
                right -= 1
    return count
