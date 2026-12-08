def unequal_triplets(nums: list[int]) -> int:
    # Wrong on purpose: never compares the first value of a triple with the last.
    n = len(nums)
    count = 0
    for i in range(n):
        for j in range(i + 1, n):
            for k in range(j + 1, n):
                if nums[i] != nums[j] and nums[j] != nums[k]:
                    count += 1
    return count
