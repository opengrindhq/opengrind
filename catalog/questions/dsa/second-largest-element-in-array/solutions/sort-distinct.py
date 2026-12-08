def second_largest(arr: list[int]) -> int:
    distinct = sorted(set(arr))
    return distinct[-2] if len(distinct) >= 2 else -1
