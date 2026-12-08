def num_subarray_product_less_than_k(nums, k):
    # Wrong on purpose: adds one for each right edge that has a valid window, not the window's width.
    if k <= 1:
        return 0
    product, left, count = 1, 0, 0
    for right, value in enumerate(nums):
        product *= value
        while product >= k:
            product //= nums[left]
            left += 1
        count += 1
    return count
