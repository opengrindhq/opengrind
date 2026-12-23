def num_subarray_product_less_than_k(nums: list[int], k: int) -> int:
    count = 0
    for start in range(len(nums)):
        product = 1
        added = 0
        for end in range(start, len(nums)):
            product *= nums[end]
            if product >= k:
                break
            added += 1
        count += added
    return count
