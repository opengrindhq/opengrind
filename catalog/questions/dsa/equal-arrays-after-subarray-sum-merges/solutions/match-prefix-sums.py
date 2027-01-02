def max_equal_length(a: list[int], b: list[int]) -> int:
    sum_a = sum(a)
    sum_b = sum(b)
    if sum_a != sum_b:
        return -1
    total_a = 0
    total_b = 0
    count = 0
    seen = set()
    for x in a:
        total_a += x
        seen.add(total_a)
    for y in b:
        total_b += y
        if total_b in seen:
            count += 1
    return count
