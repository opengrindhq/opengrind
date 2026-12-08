def num_subarray_product_less_than_k(nums, k):
    # Wrong on purpose: shrinks only while the product is above k, so a product equal to k is counted.
    if k <= 1:
        return 0
    product, left, count = 1, 0, 0
    for right, value in enumerate(nums):
        product *= value
        while product > k:
            product //= nums[left]
            left += 1
        count += right - left + 1
    return count
