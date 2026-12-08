def rearrange_array(nums: list[int]) -> list[int]:
    # Wrong on purpose: fix each wrong slot by swapping in the next value with the right sign.
    result = list(nums)
    next_search = 0
    for slot in range(len(result)):
        want_positive = slot % 2 == 0
        if (result[slot] > 0) != want_positive:
            next_search = max(next_search, slot + 1)
            while (result[next_search] > 0) != want_positive:
                next_search += 1
            result[slot], result[next_search] = result[next_search], result[slot]
    return result
