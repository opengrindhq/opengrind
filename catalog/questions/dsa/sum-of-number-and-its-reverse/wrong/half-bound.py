def sum_of_number_and_reverse(num: int) -> bool:
    # Wrong on purpose: assumes the starting number is never bigger than half of num.
    half = num // 2
    for x in range(half + 1):
        backwards = str(x)[::-1]
        reverse = int(backwards)
        total = x + reverse
        if total == num:
            return True
    return False
