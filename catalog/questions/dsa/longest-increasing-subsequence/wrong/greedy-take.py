def length_of_lis(nums: list[int]) -> int:
    # Wrong on purpose: keeps any value that beats the last one kept.
    kept = [nums[0]]
    for x in nums[1:]:
        if x > kept[-1]:
            kept.append(x)
    return len(kept)
