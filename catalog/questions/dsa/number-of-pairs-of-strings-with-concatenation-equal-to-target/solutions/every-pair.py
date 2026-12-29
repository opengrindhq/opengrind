def num_of_pairs(nums: list[str], target: str) -> int:
    total = 0
    for i in range(len(nums)):
        for j in range(len(nums)):
            if i != j:
                joined = nums[i] + nums[j]
                if joined == target:
                    total += 1
    return total
