def count_fair_indexes(a: list[int], b: list[int]) -> int:
    total_a, total_b = sum(a), sum(b)
    if total_a != total_b or total_a % 2 != 0:
        return 0
    half = total_a // 2
    left_a = left_b = 0
    count = 0
    for k in range(len(a) - 1):
        left_a += a[k]
        left_b += b[k]
        if left_a == half and left_b == half:
            count += 1
    return count
