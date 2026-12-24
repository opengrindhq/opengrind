def remove_element(nums: list[int], val: int) -> list[int]:
    result = list(nums)
    while val in result:
        place = result.index(val)
        result.pop(place)  # every number after it moves one place left
    return result
