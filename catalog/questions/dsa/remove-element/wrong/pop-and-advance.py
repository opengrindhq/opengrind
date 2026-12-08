def remove_element(nums: list[int], val: int) -> list[int]:
    # Wrong on purpose: after a removal the position still moves on, so the next number is skipped.
    result = list(nums)
    i = 0
    while i < len(result):
        if result[i] == val:
            result.pop(i)
        i += 1
    return result
