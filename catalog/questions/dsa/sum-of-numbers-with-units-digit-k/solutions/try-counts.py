def minimum_numbers(num: int, k: int) -> int:
    if num == 0:
        return 0
    smallest = 10 if k == 0 else k
    for count in range(1, 11):
        digit = count * k % 10  # the last digit of any total that count numbers make
        least = count * smallest  # the smallest total they make
        if digit == num % 10 and least <= num:
            return count
    return -1
