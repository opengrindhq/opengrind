def count_smaller_or_equal(a: list[int], b: list[int]) -> list[int]:
    result = []
    for x in a:
        count = 0
        for value in b:
            if value <= x:
                count += 1
        result.append(count)
    return result
