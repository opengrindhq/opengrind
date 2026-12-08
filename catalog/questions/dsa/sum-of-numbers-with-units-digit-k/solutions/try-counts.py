def minimum_numbers(num: int, k: int) -> int:
    if num == 0:
        return 0
    smallest = 10 if k == 0 else k
    for count in range(1, 11):
        # count numbers that each end in k add up to a number ending in count * k, and at least count * smallest.
        if (count * k - num) % 10 == 0 and count * smallest <= num:
            return count
    return -1
