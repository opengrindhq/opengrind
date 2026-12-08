def count_smaller_or_equal(a: list[int], b: list[int]) -> list[int]:
    # Wrong on purpose: stops at the first value above the element, as if b were sorted.
    result = []
    for x in a:
        count = 0
        for y in b:
            if y > x:
                break
            count += 1
        result.append(count)
    return result
