def shuffle(nums: list[int], n: int) -> list[int]:
    result = []
    for i in range(n):
        partner = n + i
        result.append(nums[i])
        result.append(nums[partner])
    return result
