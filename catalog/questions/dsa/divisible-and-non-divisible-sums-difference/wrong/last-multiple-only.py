def difference_of_sums(n: int, m: int) -> int:
    # Wrong on purpose: takes the largest multiple of m as the whole of num2.
    total = n * (n + 1) // 2
    largest_multiple = m * (n // m)
    return total - 2 * largest_multiple
