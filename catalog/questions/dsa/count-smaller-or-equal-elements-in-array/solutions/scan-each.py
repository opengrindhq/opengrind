def count_smaller_or_equal(a: list[int], b: list[int]) -> list[int]:
    return [sum(1 for y in b if y <= x) for x in a]
