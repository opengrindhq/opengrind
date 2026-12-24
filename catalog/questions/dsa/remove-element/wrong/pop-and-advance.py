def remove_element(nums: list[int], val: int) -> list[int]:
    # Wrong on purpose: after a removal the position still moves on, so the next number is skipped.
    result = list(nums)
    i = 0
    while i < len(result):
        number = result[i]
        slid = None
        if number == val:
            result.pop(i)
            slid = result[i] if i < len(result) else None  # the number now at place i, never looked at
        i += 1
    return result
