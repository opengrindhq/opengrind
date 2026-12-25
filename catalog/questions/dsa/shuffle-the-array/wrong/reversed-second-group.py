def shuffle(nums: list[int], n: int) -> list[int]:
    # Wrong on purpose: reads the second half from its end, so its values come out backwards.
    result = []
    for i in range(n):
        partner = 2 * n - 1 - i
        result.append(nums[i])
        result.append(nums[partner])
    return result
