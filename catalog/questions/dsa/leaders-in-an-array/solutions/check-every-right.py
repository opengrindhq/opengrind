def leaders(nums: list[int]) -> list[int]:
    result = []
    for i in range(len(nums)):
        is_leader = True
        for j in range(i + 1, len(nums)):
            if nums[j] >= nums[i]:
                is_leader = False
                break
        if is_leader:
            result.append(nums[i])
    return result
