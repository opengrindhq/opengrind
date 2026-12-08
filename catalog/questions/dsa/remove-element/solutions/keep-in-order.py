def remove_element(nums: list[int], val: int) -> list[int]:
    kept = []
    for number in nums:
        if number != val:
            kept.append(number)
    return kept
