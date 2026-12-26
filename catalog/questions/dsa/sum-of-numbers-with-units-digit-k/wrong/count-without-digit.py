def minimum_numbers(num: int, k: int) -> int:
    # Wrong on purpose: only the smallest total is checked, not the last digit.
    if num == 0:
        return 0
    smallest = 10 if k == 0 else k
    for count in range(1, 11):
        least = count * smallest
        if least <= num:
            return count
    return -1
