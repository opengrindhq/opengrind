def remove_element(nums: list[int], val: int) -> list[int]:
    # Wrong on purpose: removes only the first copy of val.
    result = list(nums)
    if val in result:
        result.remove(val)
    return result
