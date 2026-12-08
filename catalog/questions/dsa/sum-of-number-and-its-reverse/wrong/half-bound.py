def sum_of_number_and_reverse(num: int) -> bool:
    # Wrong on purpose: assumes the starting number is never bigger than half of num.
    for x in range(num // 2 + 1):
        if x + int(str(x)[::-1]) == num:
            return True
    return False
