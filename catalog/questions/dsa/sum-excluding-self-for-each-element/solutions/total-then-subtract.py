def sum_excluding_self(arr: list[int]) -> list[int]:
    total = sum(arr)
    return [total - x for x in arr]
