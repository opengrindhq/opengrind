def construct_transformed_array(nums: list[int]) -> list[int]:
    n = len(nums)
    result = []
    for i in range(n):
        left = abs(nums[i])  # steps left to take
        at = i
        while left > 0:
            left -= 1
            if nums[i] > 0:
                at = 0 if at == n - 1 else at + 1  # past the last position comes position 0
            else:
                at = n - 1 if at == 0 else at - 1  # before position 0 comes the last position
        result.append(nums[at])
    return result
