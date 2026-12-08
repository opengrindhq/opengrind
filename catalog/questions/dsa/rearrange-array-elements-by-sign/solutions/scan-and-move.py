def rearrange_array(nums: list[int]) -> list[int]:
    result = list(nums)
    for slot in range(len(result)):
        want_positive = slot % 2 == 0
        # Take the first value at or after this slot with the wanted sign, and move it into the slot.
        j = slot
        while (result[j] > 0) != want_positive:
            j += 1
        value = result.pop(j)
        result.insert(slot, value)
    return result
