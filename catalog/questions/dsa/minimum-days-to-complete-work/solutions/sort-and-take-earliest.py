def min_days(day1: list[int], day2: list[int]) -> int:
    works = sorted(zip(day1, day2))
    prev = 0
    for d1, d2 in works:
        prev = d2 if d2 >= prev else d1
    return prev
