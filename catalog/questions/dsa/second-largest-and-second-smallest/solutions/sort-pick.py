def second_largest_and_smallest(a: list[int]) -> list[int]:
    s = sorted(a)
    return [s[-2], s[1]]
