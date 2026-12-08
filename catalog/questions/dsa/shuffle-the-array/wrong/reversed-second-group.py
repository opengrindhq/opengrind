def shuffle(nums: list[int], n: int) -> list[int]:
    # Wrong on purpose: reads the second half from its end, so its values come out backwards.
    result = []
    for i in range(n):
        result.append(nums[i])
        result.append(nums[2 * n - 1 - i])
    return result
