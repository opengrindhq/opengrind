def remove_element(nums: list[int], val: int) -> list[int]:
    result = list(nums)
    while val in result:
        result.remove(val)
    return result
