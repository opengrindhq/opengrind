def count_fair_indexes(a: list[int], b: list[int]) -> int:
    n = len(a)
    count = 0
    # k stops at n - 2, so the right parts are never empty.
    for k in range(n - 1):
        left_a = left_b = 0
        for i in range(k + 1):
            left_a += a[i]
            left_b += b[i]
        right_a = right_b = 0
        for i in range(k + 1, n):
            right_a += a[i]
            right_b += b[i]
        if left_a == right_a == left_b == right_b:
            count += 1
    return count
