def minimum_numbers(num: int, k: int) -> int:
    # Wrong on purpose: only the size of the smallest possible sum is checked, not the last digit of the total.
    if num == 0:
        return 0
    smallest = 10 if k == 0 else k
    for count in range(1, 11):
        if count * smallest <= num:
            return count
    return -1
