def count_fair_indexes(a: list[int], b: list[int]) -> int:
    # Wrong on purpose: each array is checked for an even split on its own; the two halves are never compared.
    total_a, total_b = sum(a), sum(b)
    if total_a % 2 != 0 or total_b % 2 != 0:
        return 0
    left_a = left_b = 0
    count = 0
    for k in range(len(a) - 1):
        left_a += a[k]
        left_b += b[k]
        if 2 * left_a == total_a and 2 * left_b == total_b:
            count += 1
    return count
