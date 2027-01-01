def count_distributions(n: int) -> int:
    if n < 3:
        return 0
    count = (n - 1) * (n - 2) // 2
    high = (n - 1) // 2
    for pair in range(1, high + 1):
        third = n - 2 * pair
        if third < pair:
            count -= 3
        elif third == pair:
            count -= 1
    return count
