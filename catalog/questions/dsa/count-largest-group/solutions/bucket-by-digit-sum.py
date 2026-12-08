def count_largest_group(n: int) -> int:
    sizes = [0] * 40
    for x in range(1, n + 1):
        total, rest = 0, x
        while rest:
            total += rest % 10
            rest //= 10
        sizes[total] += 1
    largest = max(sizes)
    return sizes.count(largest)
