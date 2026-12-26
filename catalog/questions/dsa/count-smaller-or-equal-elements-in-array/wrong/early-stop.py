def count_smaller_or_equal(a: list[int], b: list[int]) -> list[int]:
    # Wrong on purpose: stops at the first value above x, as if b were sorted.
    result = []
    for x in a:
        count = 0
        for value in b:
            if value > x:
                break
            count += 1
        result.append(count)
    return result
