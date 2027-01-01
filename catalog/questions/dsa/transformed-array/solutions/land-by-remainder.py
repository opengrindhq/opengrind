def construct_transformed_array(nums: list[int]) -> list[int]:
    n = len(nums)
    result = []
    for i in range(n):
        reach = i + nums[i]  # where the move ends if the array never wrapped
        landing = reach % n  # Python's remainder is never negative here
        result.append(nums[landing])
    return result
