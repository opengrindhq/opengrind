def count_largest_group(n: int) -> int:
    sizes = [0] * 40  # a digit sum is at most 36
    for x in range(1, n + 1):
        total, rest = 0, x
        while rest > 0:
            total += rest % 10
            rest //= 10
        sizes[total] += 1
    largest = max(sizes)
    count = sizes.count(largest)
    return count
