def xor_of_duplicates(nums: list[int]) -> int:
    answer = 0
    for i in range(len(nums)):
        value = nums[i]
        twin = -1
        for j in range(i + 1, len(nums)):
            if nums[j] == value:
                twin = j
        if twin != -1:
            answer ^= value
    return answer
