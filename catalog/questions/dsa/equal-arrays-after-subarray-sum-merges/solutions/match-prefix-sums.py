def max_equal_length(a: list[int], b: list[int]) -> int:
    sum_a = sum(a)
    sum_b = sum(b)
    if sum_a != sum_b:
        return -1
    seen = set()
    total = 0
    for x in a:
        total += x
        seen.add(total)
    count = 0
    total = 0
    for y in b:
        total += y
        if total in seen:
            count += 1
    return count
