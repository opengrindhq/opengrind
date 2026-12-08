def count_ideal_numbers_in_range(low: int, high: int) -> int:
    count = 0
    for n in range(low, high + 1):
        m = n
        while m % 3 == 0:
            m //= 3
        while m % 5 == 0:
            m //= 5
        if m == 1:
            count += 1
    return count
