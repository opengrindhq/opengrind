def sum_of_three(num):
    if num % 3 != 0:
        return []
    middle = num // 3
    return [middle - 1, middle, middle + 1]
