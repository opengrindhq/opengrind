def sum_of_number_and_reverse(num: int) -> bool:
    for x in range(num + 1):
        if x + int(str(x)[::-1]) == num:
            return True
    return False
